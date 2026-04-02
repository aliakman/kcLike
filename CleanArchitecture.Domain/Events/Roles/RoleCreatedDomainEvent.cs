namespace CleanArchitecture.Domain.Events.Roles;

public sealed record RoleCreatedDomainEvent(
        string RoleName
    ) : DomainEvent;
