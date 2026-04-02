using CleanArchitecture.Infrastructure.Context;
using CleanArchitecture.Infrastructure.Persistences;

namespace CleanArchitecture.WebApi.Extensions;

public static class MigrationExtensions
{
    public static async Task ApplyMigrations(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();

        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<Program>>();
        var context = services.GetRequiredService<AppDbContext>();

        try
        {
            logger.LogInformation("Starting database migration and seeding...");

            await DbSeeder.SeedAsync(context);

            logger.LogInformation("Database migration and seeding completed successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }
}
