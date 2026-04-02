using CleanArchitecture.Domain.Events.Common;

namespace CleanArchitecture.Domain.Events;

public abstract record DomainEvent : IDomainEvent
{
    public DateTimeOffset OccurredOn { get; init; } = DateTimeOffset.Now;
}
