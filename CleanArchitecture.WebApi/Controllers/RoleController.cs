using CleanArchitecture.Application.Features.Roles.Commands;
using CleanArchitecture.Application.Features.Roles.Queries;
using CleanArchitecture.Application.Features.Users.Commands;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.WebApi.Controllers;

public class RoleController : ApiController
{
    [HttpGet]
    [Route("getallroles")]
    public async Task<IActionResult> GetAllRoles(CancellationToken cancellationToken)
    {
        var command = await Sender.Send(new GetRolesQuery(), cancellationToken);
        return HandleResult(command);
    }

    [HttpPost]
    [Route("create")]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleCommand request,
        CancellationToken cancellationToken)
    {
        var command = await Sender.Send(request, cancellationToken);
        return HandleResult(command);
    }

    [HttpPut]
    [Route("update")]
    public async Task<IActionResult> UpdateRole([FromBody] UpdateRoleCommand request,
        CancellationToken cancellationToken)
    {
        var command = await Sender.Send(request, cancellationToken);
        return HandleResult(command);
    }

    [HttpDelete]
    [Route("delete")]
    public async Task<IActionResult> DeleteRole([FromBody] DeleteRoleCommand request,
        CancellationToken cancellationToken)
    {
        var command = await Sender.Send(request, cancellationToken);
        return HandleResult(command);
    }

    [HttpPost]
    [Route("assign")]
    public async Task<IActionResult> AssignRoleToUser([FromBody] AssignRoleToUserCommand request,
        CancellationToken cancellationToken)
    {
        var command = await Sender.Send(request, cancellationToken);
        return HandleResult(command);
    }

    [HttpPost]
    [Route("remove")]
    public async Task<IActionResult> RemoveRoleFromUser([FromBody] RemoveRoleFromUserCommand request,
        CancellationToken cancellationToken)
    {
        var command = await Sender.Send(request, cancellationToken);
        return HandleResult(command);
    }
}
