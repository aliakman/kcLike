using CleanArchitecture.Application.Abstractions.Messaging;
using CleanArchitecture.Domain.SeedWork;
using CleanArchitecture.Domain.Shared.Models;
using CleanArchitecture.Domain.Users;
using FluentValidation;
using static CleanArchitecture.Domain.SeedWork.Entity;

namespace CleanArchitecture.Application.Features.Users.Commands;

public sealed record DeleteUserCommand(Guid UserId) : ICommand;

public sealed class DeleteUserValidator : AbstractValidator<DeleteUserCommand>
{
    public DeleteUserValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");
    }
}

public sealed class DeleteUserHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<DeleteUserCommand>
{
    public async Task<Result> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(new IdentityId(request.UserId), cancellationToken);

        if (user is null)
        {
            return Result.Fail("User not found.", statusCode: 404);
        }

        try
        {
            user.UserDelete();
            userRepository.Update(user);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Ok("User deleted successfully.");
        }
        catch (Exception)
        {
            return Result.Exception("An unexpected error occurred while deleting the user.");
        }
    }
}
