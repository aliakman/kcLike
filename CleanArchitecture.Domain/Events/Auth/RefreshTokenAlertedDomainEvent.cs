namespace CleanArchitecture.Domain.Events.Auth;

public sealed record RefreshTokenAlertedDomainEvent(Guid UserId,
        string IpAddress,
        string Reason
    ) : DomainEvent;
