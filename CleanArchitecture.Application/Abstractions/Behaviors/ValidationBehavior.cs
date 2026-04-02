using CleanArchitecture.Domain.Shared.Models;
using FluentValidation;
using TS.MediatR;

namespace CleanArchitecture.Application.Abstractions.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : class, IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);

        var validationFailures = await Task.WhenAll(
            _validators.Select(validator => validator.ValidateAsync(context, cancellationToken)));

        var errors = validationFailures
            .Where(validationResult => !validationResult.IsValid)
            .SelectMany(validationResult => validationResult.Errors)
            .Select(validationFailure => new ErrorDetail(
                code: "Validation.Error",
                message: validationFailure.ErrorMessage,
                field: validationFailure.PropertyName
            ))
            .ToList();

        if (errors.Any())
        {
            return CreateValidationResult(errors);
        }

        return await next();
    }

    private TResponse CreateValidationResult(List<ErrorDetail> errors)
    {
        var type = typeof(TResponse);

        if (type == typeof(Result))
        {
            return (TResponse)(object)Result.Fail(
                message: "Validation failed",
                errors: errors,
                statusCode: 400);
        }

        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Result<>))
        {
            var resultType = type.GetGenericArguments()[0];

            var failMethod = typeof(Result<>)
                .MakeGenericType(resultType)
                .GetMethod(
                    nameof(Result<object>.Fail),
                    new[] { typeof(string), typeof(List<ErrorDetail>), typeof(int) }
                );

            if (failMethod != null)
            {
                return (TResponse)failMethod.Invoke(
                    null,
                    new object[] { "Validation failed", errors, 400 })!;
            }
        }

        // Desteklenmeyen bir dönüş tipi varsa (Development aşamasında fark etmek için)
        throw new InvalidOperationException("ValidationBehavior only supports Result and Result<T> return types.");
    }
}
