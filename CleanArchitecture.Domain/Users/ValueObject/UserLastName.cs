using CleanArchitecture.Domain.Exceptions;

namespace CleanArchitecture.Domain.Users.ValueObject;

public sealed record UserLastName
{
    private const int MinLength = 2;
    private const int MaxLength = 50;
    public string Value { get; init; }
    public UserLastName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException(DomainErrors.User.NullParam, "Last name cannot be empty.");
        }
        var normalizedValue = value.Trim();

        if (value.Length < MinLength)
        {
            throw new DomainException(DomainErrors.User.InvalidFirstName, $"Last name must be at least {MinLength} characters long.");
        }

        if (value.Length > MaxLength)
        {
            throw new DomainException(DomainErrors.User.InvalidFirstName, $"Last name cannot exceed {MaxLength} characters.");
        }

        Value = value;
    }

    public static implicit operator string(UserLastName lastName) => lastName.Value;
    public override string ToString() => Value;
}
