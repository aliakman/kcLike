using CleanArchitecture.Domain.Events.Roles;
using CleanArchitecture.Domain.Roles.ValueObject;
using CleanArchitecture.Domain.SeedWork;

namespace CleanArchitecture.Domain.Roles;

public sealed class Role : Entity, IAggregate
{
    private Role()
    {

    }

    public Role(RoleName roleName)
    {
        SetRoleName(roleName);
        RaiseDomainEvent(new RoleCreatedDomainEvent(roleName));
    }

    public RoleName Name { get; private set; } = default!;

    public void SetRoleName(RoleName roleName)
    {
        Name = roleName;
    }

    public void UpdateRoleName(RoleName roleName)
    {
        string _name = Name;
        SetRoleName(roleName);
        RaiseDomainEvent(new RoleUpdatedDomainEvent(_name, roleName));
    }

    public void DeleteRole() 
    {
        Delete();
        RaiseDomainEvent(new RoleDeletedDomainEvent(Name));
    }

}
