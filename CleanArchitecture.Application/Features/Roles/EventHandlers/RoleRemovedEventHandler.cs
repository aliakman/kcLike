using CleanArchitecture.Domain.Events.Roles;
using Microsoft.Extensions.Logging;
using TS.MediatR;

namespace CleanArchitecture.Application.Features.Roles.EventHandlers;

public sealed record RoleRemovedEventHandler(
    ILogger<RoleRemovedEventHandler> logger)
    : INotificationHandler<RoleRemovedDomainEvent>
{
    public Task Handle(RoleRemovedDomainEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Security Audit: Role '{RoleName}' removed from User '{UserName}' : {UserId}",
            notification.RoleName,
            notification.UserName,
            notification.UserId);
        return Task.CompletedTask;
    }
}
