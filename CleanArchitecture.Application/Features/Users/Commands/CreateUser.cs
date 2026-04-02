using CleanArchitecture.Application.Abstractions.Messaging;
using CleanArchitecture.Domain.Exceptions;
using CleanArchitecture.Domain.Roles;
using CleanArchitecture.Domain.SeedWork;
using CleanArchitecture.Domain.Shared.Constants;
using CleanArchitecture.Domain.Shared.Models;
using CleanArchitecture.Domain.Users;
using CleanArchitecture.Domain.Users.ValueObject;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Application.Features.Users.Commands;

public sealed record CreateUserCommand(
        string FirstName,
        string LastName,
        string UserName,
        string Email,
        string Password
    ) : ICommand;
public sealed class CreateUserValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.");

        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("Username is required.")
            .MinimumLength(4).WithMessage("Username must be at least 4 characters long.")
            .MaximumLength(50).WithMessage("Username cannot exceed 50 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters long.");
    }
}
public sealed class CreateUserHandler(
    IUserRepository userRepository,
    IRoleRepository roleRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateUserCommand>
{
    public async Task<Result> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        if (await userRepository.GetQuery().AnyAsync(u => u.UserEmail == request.Email, cancellationToken))
        {
            return Result.Fail("Email is already in use.");
        }

        if (await userRepository.GetQuery().AnyAsync(u => u.UserName == request.UserName, cancellationToken))
        {
            return Result.Fail("Username is already taken.");
        }

        var memberRole = await roleRepository.GetFirstOrDefaultAsync(
            r => r.Name == RoleConstants.Member,
            cancellationToken);

        if (memberRole is null)
        {
            return Result.Fail("Default role 'Member' not found. Please contact support.", 500);
        }

        try
        {
            var user = new User(
                new UserName(request.UserName),
                new UserPassword(request.Password),
                new UserFirstName(request.FirstName),
                new UserLastName(request.LastName),
                new UserEmail(request.Email)
            );

            user.AssignRole(memberRole);
            userRepository.Add(user);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Ok("User created successfully.");
        }
        catch (DomainException ex)
        {
            return Result.Fail(ex.Message);
        }
        catch (Exception)
        {
            return Result.Exception("An unexpected error occurred while creating the user.");
        }
    }
}

