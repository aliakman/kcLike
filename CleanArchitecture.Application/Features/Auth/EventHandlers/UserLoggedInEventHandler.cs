using CleanArchitecture.Domain.Events.Auth;
using Microsoft.Extensions.Logging;
using TS.MediatR;

namespace CleanArchitecture.Application.Features.Auth.EventHandlers;

public sealed class UserLoggedInEventHandler(
    ILogger<UserLoggedInEventHandler> logger)
    : INotificationHandler<UserLoggedInDomainEvent>
{
    public Task Handle(UserLoggedInDomainEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("AUDIT: User {UserId} logged in successfully at {Time}",
            notification.UserId,
            notification.OccurredOn);

        return Task.CompletedTask;
    }
}