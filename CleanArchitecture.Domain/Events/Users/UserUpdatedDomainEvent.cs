namespace CleanArchitecture.Domain.Events.Users;

public sealed record UserUpdatedDomainEvent(Guid UserId
    ) : DomainEvent;
