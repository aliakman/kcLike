using CleanArchitecture.Domain.Events.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanArchitecture.Domain.SeedWork;

public abstract class Entity
{
    private readonly List<IDomainEvent> _domainEvents = new();
    public Entity()
    {
        Id = new IdentityId(Guid.CreateVersion7());
        IsActive = true;
    }
    public IdentityId Id { get; internal set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public IdentityId CreatedBy { get; set; } = default!;
    public DateTimeOffset? UpdatedAt { get; private set; }
    public IdentityId? UpdatedBy { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTimeOffset? DeletedAt { get; private set; }
    public IdentityId? DeletedBy { get; private set; }

    [NotMapped]
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    protected void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
    public void SetStatus(bool isActive) => IsActive = isActive;
    public void Delete()
    {
        IsDeleted = true;
    }

    public sealed record IdentityId(Guid Value)
    {
        public static implicit operator Guid(IdentityId id) => id.Value;
        public static implicit operator string(IdentityId id) => id.Value.ToString();


    }

}
