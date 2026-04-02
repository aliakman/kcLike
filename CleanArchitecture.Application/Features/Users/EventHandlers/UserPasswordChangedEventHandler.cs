using CleanArchitecture.Domain.Events.Users;
using Microsoft.Extensions.Logging;
using TS.MediatR;

namespace CleanArchitecture.Application.Features.Users.EventHandlers;

public sealed class UserPasswordChangedEventHandler(
    ILogger<UserPasswordChangedEventHandler> logger)
    : INotificationHandler<UserPasswordChangedDomainEvent>
{
    public Task Handle(UserPasswordChangedDomainEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Domain Event: Password changed for User {UserId}", notification.UserId);

        return Task.CompletedTask;

    }
}