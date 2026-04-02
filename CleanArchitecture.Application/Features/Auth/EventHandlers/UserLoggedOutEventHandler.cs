using CleanArchitecture.Domain.Events.Auth;
using Microsoft.Extensions.Logging;
using TS.MediatR;

namespace CleanArchitecture.Application.Features.Auth.EventHandlers;

public sealed record UserLoggedOutEventHandler(ILogger<UserLoggedOutEventHandler> Logger) :
    INotificationHandler<UserLoggedOutDomainEvent>
{
    public Task Handle(UserLoggedOutDomainEvent notification, CancellationToken cancellationToken)
    {
        Logger.LogInformation($"INFO: User logged out. User: {notification.UserId}, Time: {notification.OccurredOn}");
        return Task.CompletedTask;
    }
}