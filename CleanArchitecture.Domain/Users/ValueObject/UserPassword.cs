using CleanArchitecture.Domain.Exceptions;
using System.Security.Cryptography;
using System.Text;

namespace CleanArchitecture.Domain.Users.ValueObject;

public sealed record UserPassword
{
    private const int MinLength = 6;

    public byte[] PasswordHash { get; private set; } = default!;
    public byte[] PasswordSalt { get; private set; } = default!;

    private UserPassword() { }

    public UserPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new DomainException(DomainErrors.User.NullParam, "Password cannot be empty.");
        }

        if (password.Length < MinLength)
        {
            throw new DomainException(DomainErrors.User.InvalidLength, $"Password must be at least {MinLength} characters long.");
        }

        CreatePasswordHash(password);
    }

    private void CreatePasswordHash(string password)
    {
        using var hmac = new HMACSHA512();
        PasswordSalt = hmac.Key;
        PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
    }

}
