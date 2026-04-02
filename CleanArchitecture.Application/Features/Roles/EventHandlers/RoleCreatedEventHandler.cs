using CleanArchitecture.Domain.Events.Roles;
using Microsoft.Extensions.Logging;
using TS.MediatR;

namespace CleanArchitecture.Application.Features.Roles.EventHandlers;

public sealed class RoleCreatedEventHandler(
    ILogger<RoleCreatedEventHandler> logger)
    : INotificationHandler<RoleCreatedDomainEvent>
{
    public Task Handle(RoleCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Security Audit: Role '{RoleName}' created.",
            notification.RoleName);
        return Task.CompletedTask;
    }
}
