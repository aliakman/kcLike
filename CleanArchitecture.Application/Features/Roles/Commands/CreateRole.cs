using CleanArchitecture.Application.Abstractions.Messaging;
using CleanArchitecture.Domain.Exceptions;
using CleanArchitecture.Domain.Roles;
using CleanArchitecture.Domain.Roles.ValueObject;
using CleanArchitecture.Domain.SeedWork;
using CleanArchitecture.Domain.Shared.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Application.Features.Roles.Commands;

public sealed record CreateRoleCommand(string Name) : ICommand;

public sealed class CreateRoleValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Role name is required.")
            .MaximumLength(50).WithMessage("Role name cannot exceed 50 characters.");
    }
}

public sealed class CreateRoleHandler(
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateRoleCommand>
{
    public async Task<Result> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        bool isRoleExists = await roleRepository.GetQuery()
            .AnyAsync(r => r.Name == new RoleName(request.Name), cancellationToken);

        if (isRoleExists)
        {
            return Result.Fail("Role name already exists.");
        }
        try
        {
            var role = new Role(new RoleName(request.Name));
            roleRepository.Add(role);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Ok("Role created successfully.");
        }
        catch (DomainException ex)
        {
            return Result.Fail(ex.Message);
        }
        catch (Exception)
        {
            return Result.Exception("An unexpected error occurred while creating the role.");
        }
    }
}