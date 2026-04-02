using CleanArchitecture.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace CleanArchitecture.Domain.Users.ValueObject;

public sealed record UserEmail
{
    private const string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
    private const int MinLength = 5;
    private const int MaxLength = 150;
    public string Value { get; init; }

    public UserEmail(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException(DomainErrors.User.NullParam, "Email name cannot be empty.");
        }
        var normalizedValue = value.Trim();

        if (normalizedValue.Length < MinLength)
        {
            throw new DomainException(DomainErrors.User.InvalidLength, $"Email must be at least {MinLength} characters long.");
        }
        if (normalizedValue.Length > MaxLength)
        {
            throw new DomainException(DomainErrors.User.InvalidFirstName, $"Email name cannot exceed {MaxLength} characters.");
        }

        if (!Regex.IsMatch(normalizedValue, EmailPattern))
        {
            throw new DomainException(DomainErrors.User.InvalidFormat, "Invalid email format.");
        }

        Value = normalizedValue;
    }

    public static implicit operator string(UserEmail email) => email.Value;

    public override string ToString() => Value;
}
