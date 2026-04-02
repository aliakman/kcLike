using CleanArchitecture.Domain.Exceptions;
using System.Net;

namespace CleanArchitecture.Domain.RefreshTokens.ValueObject;

public sealed record RefreshTokenIpAddress
{
    public string Value { get; init; }
    public RefreshTokenIpAddress(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException(DomainErrors.RefreshToken.NullParam, "IP address cannot be empty.");
        }

        if (!IPAddress.TryParse(value, out _))
        {
            throw new DomainException(DomainErrors.RefreshToken.InvalidFormat, "Invalid IP address format.");
        }

        Value = value;
    }
    public static implicit operator string(RefreshTokenIpAddress ip) => ip.Value;
    public override string ToString() => Value;
}
