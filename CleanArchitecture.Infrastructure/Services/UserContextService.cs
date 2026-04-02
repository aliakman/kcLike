using CleanArchitecture.Application.Abstractions.Services;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace CleanArchitecture.Infrastructure.Services;

public sealed class UserContextService(IHttpContextAccessor httpContextAccessor) : IUserContextService
{
    public Guid GetUserId()
    {
        var user = httpContextAccessor.HttpContext?.User;

        if (user == null ||
            user.Identity == null ||
            !user.Identity.IsAuthenticated)
        {
            return Guid.Empty;
        }

        var idClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? user.FindFirst("sub")?.Value;

        return Guid.TryParse(idClaim, out var userId) ? userId : Guid.Empty;
    }
}
