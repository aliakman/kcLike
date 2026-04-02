using CleanArchitecture.Domain.Events.Users;
using Microsoft.Extensions.Logging;
using TS.MediatR;

namespace CleanArchitecture.Application.Features.Users.EventHandlers;

public sealed record UserUpdatedEventHandler(ILogger<UserUpdatedEventHandler> Logger) : INotificationHandler<UserUpdatedDomainEvent>
{
    public Task Handle(UserUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        Logger.LogInformation($"INFO: User updated. User: {notification.UserId}, Time: {notification.OccurredOn}");
        return Task.CompletedTask;
    }
}
