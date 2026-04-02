namespace CleanArchitecture.Domain.Events.Auth;

public sealed record UserLoggedInDomainEvent(
        Guid UserId
    ) : DomainEvent;
