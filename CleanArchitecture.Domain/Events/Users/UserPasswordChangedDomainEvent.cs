namespace CleanArchitecture.Domain.Events.Users;

public sealed record UserPasswordChangedDomainEvent(
        Guid UserId
    ) : DomainEvent;
