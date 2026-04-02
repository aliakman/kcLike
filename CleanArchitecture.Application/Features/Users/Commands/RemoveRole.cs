using CleanArchitecture.Application.Abstractions.Messaging;
using CleanArchitecture.Domain.Roles;
using CleanArchitecture.Domain.Roles.ValueObject;
using CleanArchitecture.Domain.SeedWork;
using CleanArchitecture.Domain.Shared.Models;
using CleanArchitecture.Domain.Users;
using CleanArchitecture.Domain.Users.ValueObject;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using static CleanArchitecture.Domain.SeedWork.Entity;

namespace CleanArchitecture.Application.Features.Users.Commands;

public sealed record RemoveRoleFromUserCommand(
    string UserName,
    string RoleName
) : ICommand;


public sealed class RemoveRoleFromUserValidator : AbstractValidator<RemoveRoleFromUserCommand>
{
    public RemoveRoleFromUserValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("Username is required.")
            .MinimumLength(4).WithMessage("Username must be at least 4 characters long.")
            .MaximumLength(50).WithMessage("Username cannot exceed 50 characters.");
        RuleFor(x => x.RoleName)
            .NotEmpty().WithMessage("Role name is required.")
            .MaximumLength(50).WithMessage("Role name cannot exceed 50 characters.");
    }
}

public sealed class RemoveRoleFromUserHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<RemoveRoleFromUserCommand>
{
    public async Task<Result> Handle(RemoveRoleFromUserCommand request, CancellationToken cancellationToken)
    {
        //var user = await userRepository.GetQueryWithTracking()
        //    .Include(x => x.Roles)
        //    .FirstOrDefaultAsync(x => x.Id == new IdentityId(request.UserId));
        var user = await userRepository.GetQueryWithTracking()
            .Include(x => x.Roles)
            .FirstOrDefaultAsync(x => x.UserName == new UserName(request.UserName));
        if (user is null) return Result.Fail("User not found.", statusCode: 400);

        //var role = await roleRepository.GetByIdAsync(new IdentityId(request.RoleId), cancellationToken);
        var role = await roleRepository.GetFirstOrDefaultAsync(r => r.Name == new RoleName(request.RoleName), cancellationToken);
        if (role is null) return Result.Fail("Role not found.", statusCode: 400);

        try
        {
            user.RemoveRole(role);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Ok("Role removed from user successfully.");
        }
        catch (Exception)
        {
            return Result.Exception("An error occurred while removing role.");
        }
    }
}