using CleanArchitecture.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace CleanArchitecture.Domain.Roles.ValueObject;

public sealed record RoleName
{
    private const int MinLength = 2;
    private const int MaxLength = 20;
    private const string RoleNamePattern = @"^[a-zA-Z0-9 ]+$";
    public string Value { get; init; }
    public RoleName(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            throw new DomainException(DomainErrors.Role.NullParam, "Role name cannot be empty.");
        }
        var normalizedValue = value.Trim();
        if (normalizedValue.Length < MinLength)
        {
            throw new DomainException(DomainErrors.Role.InvalidLength, $"Role name must be at least {MinLength} characters long.");
        }
        if (normalizedValue.Length > MaxLength)
        {
            throw new DomainException(DomainErrors.Role.InvalidLength, $"Role name cannot exceed {MaxLength} characters.");
        }

        if (!Regex.IsMatch(normalizedValue, RoleNamePattern))
        {
            throw new DomainException(DomainErrors.Role.InvalidFormat, "Role name can only contain letters, numbers, and spaces.");
        }

        Value = value;
    }
    public static implicit operator string(RoleName roleName) => roleName.Value;
    public override string ToString() => Value;
}
