using CleanArchitecture.Domain.Users;

namespace CleanArchitecture.Application.Abstractions.Services;

public interface IJwtProvider
{
    string GenerateToken(User user);
}
