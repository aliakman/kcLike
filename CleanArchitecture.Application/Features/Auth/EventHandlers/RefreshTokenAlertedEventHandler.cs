using CleanArchitecture.Domain.Events.Auth;
using Microsoft.Extensions.Logging;
using TS.MediatR;

namespace CleanArchitecture.Application.Features.Auth.EventHandlers;

public sealed record RefreshTokenAlertedEventHandler(ILogger<RefreshTokenAlertedEventHandler> Logger) :
    INotificationHandler<RefreshTokenAlertedDomainEvent>
{
    public Task Handle(RefreshTokenAlertedDomainEvent notification, CancellationToken cancellationToken)
    {
        Logger.LogWarning($"ALERT: Suspicious activity detected for User: {notification.UserId}, IP: {notification.IpAddress}, Time: {notification.OccurredOn}");
        return Task.CompletedTask;
    }
}
