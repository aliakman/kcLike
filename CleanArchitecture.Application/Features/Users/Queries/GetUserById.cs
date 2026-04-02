using CleanArchitecture.Application.Abstractions.Messaging;
using CleanArchitecture.Domain.Shared.Models;
using CleanArchitecture.Domain.Users;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Application.Features.Users.Queries;

public sealed record GetUserByIdQuery(Guid UserId) : IQuery<UserResponse>;

public sealed record UserResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string UserName,
    string Email,
    bool IsActive,
    DateTimeOffset CreatedOn
);

public sealed class GetUserByIdValidator : AbstractValidator<GetUserByIdQuery>
{
    public GetUserByIdValidator()
    {
        RuleFor(x => x.UserId).NotEmpty().WithMessage("User ID is required.");
    }
}

public sealed class GetUserByIdHandler(IUserRepository userRepository)
    : IQueryHandler<GetUserByIdQuery, UserResponse>
{
    public async Task<Result<UserResponse>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var userResponse = await userRepository.GetQuery()
            .AsNoTracking()
            .Where(u => u.Id == request.UserId)
            .Select(u => new UserResponse(
                u.Id,
                u.UserFirstName.Value,
                u.UserLastName.Value,
                u.UserName.Value,
                u.UserEmail.Value,
                u.IsActive,
                u.CreatedAt
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (userResponse is null)
        {
            return Result<UserResponse>.Fail("User not found.");
        }

        return Result<UserResponse>.Ok(userResponse);
    }
}
