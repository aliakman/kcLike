namespace CleanArchitecture.Domain.Events.Auth;

public sealed record UserLoggedOutDomainEvent(
        Guid UserId
    ) : DomainEvent;
