using CleanArchitecture.Domain.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using TS.MediatR;

namespace CleanArchitecture.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class ApiController : ControllerBase
{
    private ISender? _sender;
    protected ISender Sender => _sender ??= HttpContext.RequestServices.GetRequiredService<ISender>();

    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.StatusCode == 200)
        {
            return Ok(result);
        }
        else if (result.StatusCode == 400)
        {
            return BadRequest(result);
        }
        return Problem(result.Message, statusCode: 500);
    }
    protected IActionResult HandleResult(Result result)
    {
        if (result.StatusCode == 200)
        {
            return Ok(result);
        }
        else if (result.StatusCode == 400)
        {
            return BadRequest(result);
        }
        return Problem(result.Message, statusCode: 500);
    }

    protected string GetClientIp()
    {
        if (Request.Headers.TryGetValue("X-Forwarded-For", out var forwardedIp))
        {
            return forwardedIp.FirstOrDefault() ?? "unknown";
        }

        return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}