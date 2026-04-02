using CleanArchitecture.Application.Abstractions.Messaging;
using CleanArchitecture.Domain.Roles;
using CleanArchitecture.Domain.Roles.ValueObject;
using CleanArchitecture.Domain.SeedWork;
using CleanArchitecture.Domain.Shared.Models;
using CleanArchitecture.Domain.Users;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using static CleanArchitecture.Domain.SeedWork.Entity;

namespace CleanArchitecture.Application.Features.Roles.Commands;

public sealed record DeleteRoleCommand(string RoleName) : ICommand;

public sealed class DeleteRoleValidator : AbstractValidator<DeleteRoleCommand>
{
    public DeleteRoleValidator()
    {
        RuleFor(x => x.RoleName)
            .NotEmpty().WithMessage("Role name is required.")
            .MaximumLength(50).WithMessage("Role name cannot exceed 50 characters.");
    }
}

public sealed class DeleteRoleHandler(
    IRoleRepository roleRepository,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<DeleteRoleCommand>
{
    public async Task<Result> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await roleRepository.GetFirstOrDefaultAsync(r => r.Name == new RoleName(request.RoleName), cancellationToken);

        //var role = await roleRepository.GetByIdAsync(new IdentityId(request.RoleId), cancellationToken);

        if (role is null)
        {
            return Result.Fail("Role not found.", statusCode: 400);
        }

        bool isInUse = await userRepository.GetQuery()
        .AnyAsync(u => u.Roles.Any(r => r.Id == role.Id), cancellationToken);

        if (isInUse)
        {
            return Result.Fail("Cannot delete a role that is assigned to users.");
        }

        try
        {
            role.DeleteRole();
            roleRepository.Update(role);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Ok("Role deleted successfully.");
        }
        catch (Exception)
        {
            return Result.Exception("An error occurred. The role might be in use.");
        }
    }
}