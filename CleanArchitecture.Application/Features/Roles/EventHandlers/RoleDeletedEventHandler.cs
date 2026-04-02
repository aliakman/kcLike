using CleanArchitecture.Domain.Events.Roles;
using Microsoft.Extensions.Logging;
using TS.MediatR;

namespace CleanArchitecture.Application.Features.Roles.EventHandlers;

public sealed class RoleDeletedEventHandler(
    ILogger<RoleUpdatedEventHandler> logger)
    : INotificationHandler<RoleDeletedDomainEvent>
{
    public Task Handle(RoleDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Security Audit: Role '{RoleName}' deleted.",
            notification.RoleName);
        return Task.CompletedTask;
    }
}
