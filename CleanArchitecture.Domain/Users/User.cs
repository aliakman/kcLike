using CleanArchitecture.Domain.Events.Auth;
using CleanArchitecture.Domain.Events.Roles;
using CleanArchitecture.Domain.Events.Users;
using CleanArchitecture.Domain.Exceptions;
using CleanArchitecture.Domain.RefreshTokens;
using CleanArchitecture.Domain.RefreshTokens.ValueObject;
using CleanArchitecture.Domain.Roles;
using CleanArchitecture.Domain.SeedWork;
using CleanArchitecture.Domain.Shared.Constants;
using CleanArchitecture.Domain.Users.ValueObject;

namespace CleanArchitecture.Domain.Users;

public sealed class User : Entity, IAggregate, ITenant
{
    private const int MaxActiveTokenCount = 5;

    private readonly List<Role> _roles = new();
    private readonly List<RefreshToken> _refreshTokens = new();

    private User() { }
    private User(IdentityId id,
        UserName userName,
        UserPassword userPassword,
        UserFirstName userFirstName,
        UserLastName userLastName,
        UserEmail userEmail)
    {
        Id = id;
        SetUserName(userName);
        SetPassword(userPassword);
        SetFirstName(userFirstName);
        SetLastName(userLastName);
        SetEmail(userEmail);
        RaiseDomainEvent(new UserCreatedDomainEvent(Id, userEmail, userFirstName));
    }

    public static User CreateAdmin(UserPassword password)
    {
        return new User(
            id: AdminConstants.IdentityId,
            userFirstName: new UserFirstName(AdminConstants.FirstName),
            userLastName: new UserLastName(AdminConstants.LastName),
            userName: new UserName(AdminConstants.UserName),
            userEmail: new UserEmail(AdminConstants.Email),
            userPassword: password
        );
    }

    public User(UserName userName,
        UserPassword userPassword,
        UserFirstName userFirstName,
        UserLastName userLastName,
        UserEmail userEmail)
    {
        SetUserName(userName);
        SetPassword(userPassword);
        SetFirstName(userFirstName);
        SetLastName(userLastName);
        SetEmail(userEmail);
        RaiseDomainEvent(new UserCreatedDomainEvent(Id, userEmail, userFirstName));
    }
    public Guid TenantId { get; set; }
    public UserName UserName { get; private set; } = default!;
    public UserPassword UserPassword { get; private set; } = default!;
    public UserFirstName UserFirstName { get; private set; } = default!;
    public UserLastName UserLastName { get; private set; } = default!;
    public UserEmail UserEmail { get; private set; } = default!;
    public IReadOnlyCollection<Role> Roles => _roles.AsReadOnly();
    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();
    public string UserFullName => $"{UserFirstName} {UserLastName}";

    public void SetUserName(UserName userName) => UserName = userName;
    public bool VerifyPasswordHash(string password)
    {
        using var hmac = new System.Security.Cryptography.HMACSHA512(UserPassword.PasswordSalt);
        var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
        return computedHash.SequenceEqual(UserPassword.PasswordHash);
    }
    public void SetPassword(UserPassword password) => UserPassword = password;
    public void ChangePassword(UserPassword newPassword)
    {
        SetPassword(newPassword);
        RaiseDomainEvent(new UserPasswordChangedDomainEvent(Id));
    }
    public void SetEmail(UserEmail email) => UserEmail = email;
    public void SetFirstName(UserFirstName firstName)
    {
        if (firstName is null)
        {
            throw new DomainException(DomainErrors.User.NullParam, "FirstName cannot be null");
        }

        UserFirstName = firstName;
    }
    public void SetLastName(UserLastName lastName) => UserLastName = lastName;
    public void UpdateUserInfo(
        UserFirstName firstName,
        UserLastName lastName)
    {
        SetFirstName(firstName);
        SetLastName(lastName);
        RaiseDomainEvent(new UserUpdatedDomainEvent(Id));
    }
    public void UserDelete()
    {
        SetStatus(false);
        Delete();
        new UserDeletedDomainEvent(Id);
    }
    public void AssignRole(Role role)
    {
        if (_roles.Any(r => r.Id == role.Id))
        {
            return;
        }
        _roles.Add(role);
        RaiseDomainEvent(new RoleAssignedDomainEvent(Id, UserName, role.Id, role.Name));
    }
    public void RemoveRole(Role role)
    {
        var existingRole = _roles.FirstOrDefault(r => r.Id == role.Id);
        if (existingRole != null)
        {
            _roles.Remove(existingRole);
            RaiseDomainEvent(new RoleRemovedDomainEvent(Id, UserName, role.Id, role.Name));
        }
    }
    public void AddRefreshToken(RefreshToken refreshToken, bool Auth = false)
    {
        var activeTokens = _refreshTokens.Where(t => t.IsOk).ToList();
        if (activeTokens.Count >= MaxActiveTokenCount)
        {
            var oldestToken = activeTokens
                .OrderBy(t => t.CreatedOn)
                .First();

            oldestToken.Revoke(
                ipAddress: refreshToken.CreatedByIp,
                reason: "Device limit reached. Oldest session revoked.",
                replacedByToken: null
            );
        }
        _refreshTokens.Add(refreshToken);
        if (Auth)
        {
            RaiseDomainEvent(new UserLoggedInDomainEvent(Id));
        }

    }
    public bool RefreshAccessToken(
    RefreshTokenValue currentTokenValue,
    RefreshToken newRefreshToken,
    RefreshTokenIpAddress ipAddress,
    string reason = "Token rotation")
    {
        var token = _refreshTokens.SingleOrDefault(t => t.Token == currentTokenValue);

        if (token == null)
        {
            return false;
        }

        if (token.IsOk)
        {
            token.Revoke(
                ipAddress: ipAddress,
                reason: reason,
                replacedByToken: newRefreshToken.Token);

            AddRefreshToken(newRefreshToken);
            RaiseDomainEvent(new RefreshTokenRevokedDomainEvent(Id, ipAddress, reason));
            return true;
        }

        if (token.IsRevoked)
        {
            RevokeDescendantToken(token, ipAddress);
            RaiseDomainEvent(new RefreshTokenAlertedDomainEvent(Id, ipAddress, reason));
        }

        return false;
    }

    public void RevokeSpecificToken(
    RefreshTokenValue tokenValue,
    RefreshTokenIpAddress ipAddress,
    string reason = "Manual Logout")
    {
        var token = _refreshTokens.SingleOrDefault(t => t.Token == tokenValue);

        if (token != null && token.IsOk)
        {
            token.Revoke(ipAddress, reason);
            RaiseDomainEvent(new UserLoggedOutDomainEvent(Id));
        }
    }

    public void RevokeAllRefreshTokens(
    RefreshTokenIpAddress ipAddress,
    string reason)
    {
        var activeTokens = _refreshTokens.Where(t => t.IsActive).ToList();

        foreach (var token in activeTokens)
        {
            token.Revoke(ipAddress, reason);
        }
    }
    private void RevokeDescendantToken(RefreshToken revokedToken, RefreshTokenIpAddress ipAddress)
    {
        if (revokedToken.ReplacedByToken != null)
        {
            var childToken = _refreshTokens.SingleOrDefault(x => x.Token == revokedToken.ReplacedByToken);
            if (childToken != null)
            {
                if (childToken.IsActive)
                {
                    childToken.Revoke(ipAddress, reason: "Attempted reuse of ancestor token");
                }

                RevokeDescendantToken(childToken, ipAddress);
            }
        }
    }


}
