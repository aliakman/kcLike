using CleanArchitecture.Domain.Events.Roles;
using Microsoft.Extensions.Logging;
using TS.MediatR;

namespace CleanArchitecture.Application.Features.Roles.EventHandlers;

public sealed class RoleUpdatedEventHandler(
    ILogger<RoleUpdatedEventHandler> logger)
    : INotificationHandler<RoleUpdatedDomainEvent>
{
    public Task Handle(RoleUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Security Audit: Role name updated from '{OldRoleName}' to '{NewRoleName}'",
            notification.OldRoleName,
            notification.NewRoleName);
        return Task.CompletedTask;
    }
}
