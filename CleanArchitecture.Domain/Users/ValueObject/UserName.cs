using CleanArchitecture.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace CleanArchitecture.Domain.Users.ValueObject;

public sealed record UserName
{
    private const int MinLength = 4;
    private const int MaxLength = 50;

    private const string UserNamePattern = @"^[a-zA-Z0-9_]+$";
    public string Value { get; init; }
    public UserName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException(DomainErrors.User.NullParam, "Username cannot be empty.");
        }
        var normalizedValue = value.Trim();

        if (normalizedValue.Length < MinLength)
        {
            throw new DomainException(DomainErrors.User.InvalidLength, $"Username must be at least {MinLength} characters long.");
        }

        if (normalizedValue.Length > MaxLength)
        {
            throw new DomainException(DomainErrors.User.InvalidLength, $"Username must not exceed {MaxLength} characters.");
        }

        if (!Regex.IsMatch(normalizedValue, UserNamePattern))
        {
            throw new DomainException(DomainErrors.User.InvalidFormat, "Username can only contain letters, numbers, and underscores (_).");
        }

        Value = normalizedValue;
    }

    public static implicit operator string(UserName userName) => userName.Value;

    public override string ToString() => Value;
}
