using CleanArchitecture.Domain.Events.Roles;
using Microsoft.Extensions.Logging;
using TS.MediatR;

namespace CleanArchitecture.Application.Features.Roles.EventHandlers;

public sealed class RoleAssignedEventHandler(
    ILogger<RoleAssignedEventHandler> logger)
    : INotificationHandler<RoleAssignedDomainEvent>
{
    public Task Handle(RoleAssignedDomainEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Security Audit: Role '{RoleName}' assigned to User '{UserName}' : {UserId}",
            notification.RoleName,
            notification.UserName,
            notification.UserId);
        return Task.CompletedTask;
    }
}
