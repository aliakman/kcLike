using CleanArchitecture.Application.Abstractions.Messaging;
using CleanArchitecture.Domain.Exceptions;
using CleanArchitecture.Domain.SeedWork;
using CleanArchitecture.Domain.Shared.Models;
using CleanArchitecture.Domain.Users;
using CleanArchitecture.Domain.Users.ValueObject;
using FluentValidation;
using static CleanArchitecture.Domain.SeedWork.Entity;

namespace CleanArchitecture.Application.Features.Users.Commands;

public sealed record ChangePasswordCommand(
    Guid UserId,
    string CurrentPassword,
    string NewPassword
) : ICommand;

public sealed class ChangePasswordValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");

        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("Current password is required.");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("New password is required.")
            .MinimumLength(6).WithMessage("New password must be at least 6 characters long.")
            .NotEqual(x => x.CurrentPassword).WithMessage("New password cannot be the same as the current password.");
    }
}

public sealed class ChangePasswordHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<ChangePasswordCommand>
{
    public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(new IdentityId(request.UserId), cancellationToken);

        if (user is null)
        {
            return Result.Fail("User not found.", statusCode: 404);
        }

        try
        {
            user.SetPassword(new UserPassword(request.NewPassword));
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Ok("Password changed successfully.");
        }
        catch (DomainException ex)
        {
            return Result.Fail(ex.Message);
        }
        catch (Exception)
        {
            return Result.Exception("An unexpected error occurred while changing the password.");
        }
    }
}
