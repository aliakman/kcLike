namespace CleanArchitecture.Domain.Events.Roles;

public sealed record RoleDeletedDomainEvent(
        string RoleName
    ) : DomainEvent;
