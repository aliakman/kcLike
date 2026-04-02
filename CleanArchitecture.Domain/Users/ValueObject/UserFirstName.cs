using CleanArchitecture.Domain.Exceptions;

namespace CleanArchitecture.Domain.Users.ValueObject;

public sealed record UserFirstName
{
    private const int MinLength = 2;
    private const int MaxLength = 50;
    public string Value { get; init; }
    public UserFirstName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException(DomainErrors.User.NullParam, "First name cannot be empty.");
        }
        var normalizedValue = value.Trim();

        if (value.Length < MinLength)
        {
            throw new DomainException(DomainErrors.User.InvalidFirstName, $"First name must be at least {MinLength} characters long.");
        }

        if (value.Length > MaxLength)
        {
            throw new DomainException(DomainErrors.User.InvalidFirstName, $"First name cannot exceed {MaxLength} characters.");
        }

        Value = value;
    }

    public static implicit operator string(UserFirstName firstName) => firstName.Value;
    public override string ToString() => Value;
}
