namespace CleanArchitecture.Domain.Events.Auth;

public sealed record RefreshTokenRevokedDomainEvent(
        Guid UserId,
        string IpAddress,
        string Reason
    ) : DomainEvent;
