using CleanArchitecture.Application.Features.Users.Commands;
using CleanArchitecture.Application.Features.Users.Queries;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.WebApi.Controllers;

public class UserController : ApiController
{
    [HttpGet]
    [Route("{UserId}")]
    public async Task<IActionResult> GetUser([FromRoute] GetUserByIdQuery request,
        CancellationToken cancellationToken)
    {
        var command = await Sender.Send(request, cancellationToken);
        return HandleResult(command);
    }

    [HttpPost]
    [Route("register")]
    public async Task<IActionResult> RegisterUser([FromBody] CreateUserCommand request,
        CancellationToken cancellationToken)
    {
        var command = await Sender.Send(request, cancellationToken);
        return HandleResult(command);
    }

    [HttpPut]
    [Route("update")]
    public async Task<IActionResult> UpdateUser([FromBody] UpdateUserCommand request,
        CancellationToken cancellationToken)
    {
        var command = await Sender.Send(request, cancellationToken);
        return HandleResult(command);
    }

    [HttpDelete]
    [Route("{UserId}")]
    public async Task<IActionResult> DeleteUser([FromRoute] DeleteUserCommand request,
        CancellationToken cancellationToken)
    {
        var command = await Sender.Send(request, cancellationToken);
        return HandleResult(command);
    }
}
