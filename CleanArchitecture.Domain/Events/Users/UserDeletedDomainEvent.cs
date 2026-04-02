namespace CleanArchitecture.Domain.Events.Users;

public sealed record UserDeletedDomainEvent(Guid UserId
    ) : DomainEvent;
