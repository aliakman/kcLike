using CleanArchitecture.Application.Features.Auth.Commands;
using CleanArchitecture.WebApi.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CleanArchitecture.WebApi.Controllers;

public sealed class AuthController : ApiController
{
    [HttpPost("login")]
    [EnableRateLimiting(RateLimitPolicies.Login)]
    public async Task<IActionResult> Login(
        [FromBody] LoginCommand request,
        CancellationToken cancellationToken)
    {
        var command = request with { IpAddress = GetClientIp() };

        var result = await Sender.Send(command, cancellationToken);

        return HandleResult(result);
    }

    [HttpPost("refresh")]
    [EnableRateLimiting(RateLimitPolicies.General)]
    public async Task<IActionResult> RefreshToken(
        [FromBody] RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        var command = request with { IpAddress = GetClientIp() };

        var result = await Sender.Send(command, cancellationToken);

        return HandleResult(result);
    }

    [HttpPost("logout")]
    [EnableRateLimiting(RateLimitPolicies.General)]
    public async Task<IActionResult> Revoke(
        [FromBody] RevokeTokenCommand request,
        CancellationToken cancellationToken)
    {
        var command = request with { IpAddress = GetClientIp() };

        var result = await Sender.Send(command, cancellationToken);

        return HandleResult(result);
    }
}
