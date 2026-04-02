using CleanArchitecture.Application.Abstractions.Messaging;
using CleanArchitecture.Application.Features.Users.Queries;
using CleanArchitecture.Domain.Roles;
using CleanArchitecture.Domain.Shared.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Application.Features.Roles.Queries;

public sealed record GetRolesQuery() : IQuery<List<RoleResponse>>;

public sealed record RoleResponse(
    Guid RoleId,
    string RoleName
);

public sealed class GetRolesValidator : AbstractValidator<GetRolesQuery>
{
    public GetRolesValidator()
    {
    }
}

public sealed class GetRolesHandler(IRoleRepository roleRepository)
    : IQueryHandler<GetRolesQuery, List<RoleResponse>>
{
    public async Task<Result<List<RoleResponse>>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
    {
        var roles = await roleRepository.GetQuery()
            .AsNoTracking()
            .Select(r => new RoleResponse(
                r.Id,
                r.Name.Value
            ))
            .ToListAsync(cancellationToken);

        if (roles is null)
        {
            return Result<List<RoleResponse>>.Fail("There is not any role.");
        }

        return Result<List<RoleResponse>>.Ok(roles);
    }
}
