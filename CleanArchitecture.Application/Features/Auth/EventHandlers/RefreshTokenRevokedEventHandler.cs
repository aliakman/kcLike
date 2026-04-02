using CleanArchitecture.Domain.Events.Auth;
using Microsoft.Extensions.Logging;
using TS.MediatR;

namespace CleanArchitecture.Application.Features.Auth.EventHandlers;

public sealed class RefreshTokenRevokedEventHandler(
    ILogger<RefreshTokenRevokedEventHandler> logger)
    : INotificationHandler<RefreshTokenRevokedDomainEvent>
{
    public Task Handle(RefreshTokenRevokedDomainEvent notification, CancellationToken cancellationToken)
    {
        logger.LogWarning("SECURITY: Session revoked. User: {UserId}, IP: {Ip}, Reason: {Reason}, Time: {Time}",
            notification.UserId,
            notification.IpAddress,
            notification.Reason,
            notification.OccurredOn);

        return Task.CompletedTask;
    }
}
