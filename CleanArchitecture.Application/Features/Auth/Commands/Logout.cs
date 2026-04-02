using CleanArchitecture.Application.Abstractions.Messaging;
using CleanArchitecture.Domain.Exceptions;
using CleanArchitecture.Domain.RefreshTokens.ValueObject;
using CleanArchitecture.Domain.SeedWork;
using CleanArchitecture.Domain.Shared.Models;
using CleanArchitecture.Domain.Users;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Application.Features.Auth.Commands;

public sealed record RevokeTokenCommand(
    string RefreshToken,
    string IpAddress = "0.0.0.0"
) : ICommand;

public sealed class RevokeTokenValidator : AbstractValidator<RevokeTokenCommand>
{
    public RevokeTokenValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty().WithMessage("Token is required.");
    }
}

public sealed class RevokeTokenHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<RevokeTokenCommand>
{
    public async Task<Result> Handle(RevokeTokenCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetQueryWithTracking()
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == request.RefreshToken), cancellationToken);

        if (user is null)
        {
            return Result.Fail("Token not found.");
        }

        try
        {
            user.RevokeSpecificToken(
           new RefreshTokenValue(request.RefreshToken),
           new RefreshTokenIpAddress(request.IpAddress),
           reason: "Manual Logout"
           );

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Ok("Logged out successfully.");
        }
        catch (DomainException ex)
        {
            return Result.Fail(ex.Message);
        }
        catch (Exception)
        {
            return Result.Exception("An unexpected error occurred while logout the user.");
        }


    }
}