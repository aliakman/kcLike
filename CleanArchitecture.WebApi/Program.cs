using CleanArchitecture.Application;
using CleanArchitecture.Domain.Exceptions;
using CleanArchitecture.Infrastructure;
using CleanArchitecture.WebApi.Exceptions;
using CleanArchitecture.WebApi.Extensions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using Serilog;
using Serilog.Events;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration.ReadFrom.Configuration(context.Configuration);

    if (context.HostingEnvironment.IsDevelopment())
    {
        configuration.WriteTo.Console(
            outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{SourceContext}] {Message:lj}{NewLine}{Exception}",
            theme: Serilog.Sinks.SystemConsole.Themes.AnsiConsoleTheme.Literate
        );
        // configuration.WriteTo.Debug(); 
    }
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;

    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(e => e.Value is not null && e.Value.Errors.Count > 0)
            .SelectMany(x => x.Value!.Errors.Select(e =>
            {
                string errorMessage = !string.IsNullOrWhiteSpace(e.ErrorMessage)
                    ? e.ErrorMessage
                    : e.Exception?.Message ?? "Invalid value.";

                string propertyName = x.Key ?? string.Empty;

                return new ValidationFailure(propertyName, errorMessage);
            }))
            .ToList();

        throw new ValidationException(errors);
    };
});

builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true;
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        b => b.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;

        options.SerializerSettings.Converters.Add(new StringEnumConverter());

        options.SerializerSettings.ContractResolver = new DefaultContractResolver
        {
            NamingStrategy = new CamelCaseNamingStrategy()
        };

        options.SerializerSettings.Formatting = Formatting.None;
    });

builder.Services.AddRateLimiting();

var app = builder.Build();

app.UseExceptionHandler();

if (!app.Environment.IsDevelopment())
{
    app.UseRateLimiter();
}

await app.ApplyMigrations();

app.UseSerilogRequestLogging(opt =>
{
    opt.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0} ms";

    opt.GetLevel = (ctx, _, ex) =>
    {
        if (ex is ValidationException || ex is DomainException || ctx.Items.ContainsKey("IsBusinessRuleBroken"))
        {
            return LogEventLevel.Warning;
        }

        if (ex != null || ctx.Response.StatusCode > 499)
            return LogEventLevel.Error;

        if (ctx.Request.Path.Value?.EndsWith("/health") == true)
            return LogEventLevel.Verbose;

        return LogEventLevel.Information;
    };

    opt.EnrichDiagnosticContext = (diag, ctx) =>
    {
        int visibleStatusCode = ctx.Response.StatusCode;
        if (ctx.Items.ContainsKey("IsBusinessRuleBroken"))
        {
            visibleStatusCode = 400;
        }

        diag.Set("StatusCode", visibleStatusCode);

        diag.Set("ClientIP", ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown");

        if (ctx.User.Identity?.IsAuthenticated == true)
        {
            var userId = ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                diag.Set("UserId", userId);
            }
        }
    };
});

//app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Lifetime.ApplicationStarted.Register(() =>
{
    Log.Information("Application Started.");
});

app.Lifetime.ApplicationStopped.Register(() =>
{
    Log.Warning("Application Stopped.");
});

app.Run();
