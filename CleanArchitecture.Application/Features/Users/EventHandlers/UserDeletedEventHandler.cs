using CleanArchitecture.Domain.Events.Users;
using TS.MediatR;

namespace CleanArchitecture.Application.Features.Users.EventHandlers;

public sealed record UserDeletedEventHandler() : INotificationHandler<UserDeletedDomainEvent>
{
    public Task Handle(UserDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"INFO: User deleted. User: {notification.UserId}, Time: {notification.OccurredOn}");
        return Task.CompletedTask;
    }
}
