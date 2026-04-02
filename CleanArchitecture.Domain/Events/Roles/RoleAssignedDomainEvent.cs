namespace CleanArchitecture.Domain.Events.Roles;

public sealed record RoleAssignedDomainEvent(
        Guid UserId,
        string UserName,
        Guid RoleId,
        string RoleName
    ) : DomainEvent;
