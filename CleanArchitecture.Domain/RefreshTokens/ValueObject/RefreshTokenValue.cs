using CleanArchitecture.Domain.Exceptions;

namespace CleanArchitecture.Domain.RefreshTokens.ValueObject;

public sealed record RefreshTokenValue
{
    public string Value { get; init; }

    public RefreshTokenValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException(DomainErrors.User.NullParam, "Token value cannot be null.");
        }

        Value = value;
    }

    public static RefreshTokenValue New() => new(Convert.ToBase64String(Guid.NewGuid().ToByteArray()));

    public static implicit operator string(RefreshTokenValue token) => token.Value;
    public override string ToString() => Value;
}
