using CleanArchitecture.Domain.Events.Users;
using Microsoft.Extensions.Logging;
using TS.MediatR;

namespace CleanArchitecture.Application.Features.Users.EventHandlers;

public sealed class UserCreatedEventHandler(
    ILogger<UserCreatedEventHandler> logger)
    : INotificationHandler<UserCreatedDomainEvent>
{
    public Task Handle(UserCreatedDomainEvent notification, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Domain Event: User created with ID {UserId} at {OccurredOn}",
            notification.UserId, notification.OccurredOn);

        return Task.CompletedTask;
    }
}