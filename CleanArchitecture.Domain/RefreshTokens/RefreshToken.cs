using CleanArchitecture.Domain.RefreshTokens.ValueObject;
using CleanArchitecture.Domain.SeedWork;

namespace CleanArchitecture.Domain.RefreshTokens;

public sealed class RefreshToken : Entity
{
    private RefreshToken() { }

    public RefreshToken(
        RefreshTokenValue value,
        RefreshTokenExpirationDate expirationDate,
        RefreshTokenIpAddress createdByIp)
    {
        Token = value;
        ExpirationDate = expirationDate;
        CreatedByIp = createdByIp;
        CreatedOn = DateTimeOffset.Now;
    }

    public RefreshTokenValue Token { get; private set; } = default!;
    public RefreshTokenExpirationDate ExpirationDate { get; private set; } = default!;
    public RefreshTokenIpAddress CreatedByIp { get; private set; } = default!;
    public DateTimeOffset CreatedOn { get; private set; }
    public DateTimeOffset? RevokedOn { get; private set; }
    public RefreshTokenIpAddress? RevokedByIp { get; private set; }
    public RefreshTokenValue? ReplacedByToken { get; private set; }
    public string? ReasonRevoked { get; private set; }
    public bool IsExpired => ExpirationDate.IsExpired;
    public bool IsRevoked => RevokedOn != null;
    public bool IsOk => !IsRevoked && !IsExpired;

    public void Revoke(
        RefreshTokenIpAddress ipAddress,
        string? reason = null,
        RefreshTokenValue? replacedByToken = null)
    {
        RevokedOn = DateTimeOffset.Now;
        RevokedByIp = ipAddress;
        ReasonRevoked = reason;
        ReplacedByToken = replacedByToken;
    }
}
