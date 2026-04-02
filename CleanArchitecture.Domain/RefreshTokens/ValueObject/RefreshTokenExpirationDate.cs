using CleanArchitecture.Domain.Exceptions;

namespace CleanArchitecture.Domain.RefreshTokens.ValueObject;

public sealed record RefreshTokenExpirationDate
{
    public DateTimeOffset Value { get; init; }
    public RefreshTokenExpirationDate(DateTimeOffset value)
    {
        if (value <= DateTimeOffset.Now)
        {
            throw new DomainException(DomainErrors.RefreshToken.InvalidParam, "The expiration date cannot be in the past.");
        }

        Value = value;
    }
    public bool IsExpired => DateTimeOffset.Now >= Value;

    public static implicit operator DateTimeOffset(RefreshTokenExpirationDate date) => date.Value;
    public static RefreshTokenExpirationDate Create(TimeSpan duration)
    {
        return new RefreshTokenExpirationDate(DateTimeOffset.Now.Add(duration));
    }
}

