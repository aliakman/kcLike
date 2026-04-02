namespace CleanArchitecture.Domain.Events.Roles;

public sealed record RoleRemovedDomainEvent(Guid UserId,
        string UserName,
        Guid RoleId,
        string RoleName) : DomainEvent;

