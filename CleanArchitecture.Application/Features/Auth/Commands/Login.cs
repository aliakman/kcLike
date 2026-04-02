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

public sealed record LoginCommand(
    string Email,
    string Password,
    string IpAddress = "0.0.0.0"
) : ICommand<LoginResponse>;

public sealed record LoginResponse(string AccessToken, string RefreshToken);

public sealed class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.");
    }
}

public sealed class LoginHandler(
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IJwtProvider jwtProvider) : ICommandHandler<LoginCommand, LoginResponse>
{
    public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetQueryWithTracking()
            .Include(x => x.Roles)
            .Include(x => x.RefreshTokens)
            .FirstOrDefaultAsync(u => u.UserEmail == request.Email, cancellationToken);

        if (user is null || !user.VerifyPasswordHash(request.Password))
        {
            return Result<LoginResponse>.Fail("Invalid email or password.");
        }
        try
        {
            string accessToken = jwtProvider.GenerateToken(user);


            var refreshToken = new RefreshToken(
                new RefreshTokenValue(Guid.NewGuid().ToString("N")),
                new RefreshTokenExpirationDate(DateTime.Now.AddDays(7)),
                new RefreshTokenIpAddress(request.IpAddress)
            );

            user.AddRefreshToken(refreshToken, true);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<LoginResponse>.Ok(
                new LoginResponse(accessToken, refreshToken.Token),
                "Login successful.");
        }
        catch (DomainException ex)
        {
            return Result<LoginResponse>.Fail(ex.Message);
        }
        catch (Exception)
        {
            return Result<LoginResponse>.Exception("An unexpected error occurred while login the user.");
        }
    }
}
