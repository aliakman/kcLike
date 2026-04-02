using CleanArchitecture.Application.Abstractions.Messaging;
using CleanArchitecture.Domain.Roles;
using CleanArchitecture.Domain.Roles.ValueObject;
using CleanArchitecture.Domain.SeedWork;
using CleanArchitecture.Domain.Shared.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using static CleanArchitecture.Domain.SeedWork.Entity;

namespace CleanArchitecture.Application.Features.Roles.Commands;

public sealed record UpdateRoleCommand(string CurrentRoleName, 
    string NewRoleName) : ICommand;

public sealed class UpdateRoleValidator : AbstractValidator<UpdateRoleCommand>
{
    public UpdateRoleValidator()
    {
        RuleFor(x => x.CurrentRoleName)
            .NotEmpty().WithMessage("Role name is required.")
            .MaximumLength(50).WithMessage("Role name cannot exceed 50 characters.");
        RuleFor(x => x.NewRoleName)
            .NotEmpty().WithMessage("Role name is required.")
            .MaximumLength(50).WithMessage("Role name cannot exceed 50 characters.");
    }
}

public sealed class UpdateRoleHandler(
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateRoleCommand>
{
    public async Task<Result> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        if (await roleRepository.GetQuery().AnyAsync(r => r.Name == new RoleName(request.NewRoleName), cancellationToken))
        {
            return Result.Fail("Role is already exist.");
        }

        //var role = await roleRepository.GetByIdAsync(new IdentityId(request.RoleId), cancellationToken);
        var role = await roleRepository.GetFirstOrDefaultAsync(r => r.Name == new RoleName(request.CurrentRoleName), cancellationToken);

        if (role is null) return Result.Fail("Role not found.", statusCode: 400);

        try
        {
            role.UpdateRoleName(new RoleName(request.NewRoleName));
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Ok("Role updated successfully.");
        }
        catch (Exception)
        {
            return Result.Exception("An error occurred while assigning role.");
        }
    }
}