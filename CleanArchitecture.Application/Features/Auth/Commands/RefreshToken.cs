using CleanArchitecture.Application.Abstractions.Messaging;
using CleanArchitecture.Application.Abstractions.Services;
using CleanArchitecture.Domain.Exceptions;
using CleanArchitecture.Domain.RefreshTokens;
using CleanArchitecture.Domain.RefreshTokens.ValueObject;
using CleanArchitecture.Domain.SeedWork;
using CleanArchitecture.Domain.Shared.Models;
using CleanArchitecture.Domain.Users;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Application.Features.Auth.Commands;

public sealed record RefreshTokenCommand(
    string RefreshToken,
    string IpAddress = "0.0.0.0"
) : ICommand<LoginResponse>;

public sealed class RefreshTokenValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty().WithMessage("Refresh token is required.");
    }
}

public sealed class RefreshTokenHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IJwtProvider jwtProvider) : ICommandHandler<RefreshTokenCommand, LoginResponse>
{
    public async Task<Result<LoginResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {

        var user = await userRepository.GetQueryWithTracking()
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == request.RefreshToken), cancellationToken);

        if (user is null)
        {
            return Result<LoginResponse>.Fail("Invalid refresh token.");
        }

        try
        {
            string newAccessToken = jwtProvider.GenerateToken(user);

            var newRefreshTokenEntity = new RefreshToken(
                new RefreshTokenValue(Guid.NewGuid().ToString("N")),
                new RefreshTokenExpirationDate(DateTime.UtcNow.AddDays(7)),
                new RefreshTokenIpAddress(request.IpAddress)
            );

            var refreshResult = user.RefreshAccessToken(
                new RefreshTokenValue(request.RefreshToken),
                newRefreshTokenEntity,
                new RefreshTokenIpAddress(request.IpAddress)
            );

            await unitOfWork.SaveChangesAsync(cancellationToken);
            if (!refreshResult)
            {

                return Result<LoginResponse>.Fail("Invalid or expired refresh token.");
            }
            return Result<LoginResponse>.Ok(
                new LoginResponse(newAccessToken, newRefreshTokenEntity.Token),
                "Token refreshed successfully.");
        }
        catch (DomainException ex)
        {
            return Result<LoginResponse>.Fail(ex.Message);
        }
        catch (Exception)
        {
            return Result<LoginResponse>.Exception("An unexpected error occurred while logout the user.");
        }


    }
}
