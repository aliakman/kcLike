using CleanArchitecture.Application.Abstractions.Messaging;
using CleanArchitecture.Domain.Exceptions;
using CleanArchitecture.Domain.SeedWork;
using CleanArchitecture.Domain.Shared.Models;
using CleanArchitecture.Domain.Users;
using CleanArchitecture.Domain.Users.ValueObject;
using FluentValidation;
using static CleanArchitecture.Domain.SeedWork.Entity;

namespace CleanArchitecture.Application.Features.Users.Commands;

public sealed record UpdateUserCommand(
    Guid UserId,
    string FirstName,
    string LastName
) : ICommand;

public sealed class UpdateUserValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.");
    }
}

public sealed class UpdateUserHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateUserCommand>
{
    public async Task<Result> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(new IdentityId(request.UserId), cancellationToken);

        if (user is null)
        {
            return Result.Fail("User not found.", statusCode: 400);
        }

        try
        {
            user.UpdateUserInfo(new UserFirstName(request.FirstName),
                new UserLastName(request.LastName));

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Ok("User profile updated successfully.");
        }
        catch (DomainException ex)
        {
            return Result.Fail(ex.Message);
        }
        catch (Exception)
        {
            return Result.Exception("An unexpected error occurred while updating the profile.");
        }
    }
}