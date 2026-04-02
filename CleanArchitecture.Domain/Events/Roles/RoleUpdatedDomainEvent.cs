namespace CleanArchitecture.Domain.Events.Roles;

public sealed record RoleUpdatedDomainEvent(
        string OldRoleName,
        string NewRoleName
    ) : DomainEvent;
