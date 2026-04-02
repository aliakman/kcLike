namespace CleanArchitecture.Domain.Events.Users;

public sealed record UserCreatedDomainEvent(
        Guid UserId,
        string Email,
        string FirstName
    ) : DomainEvent;
