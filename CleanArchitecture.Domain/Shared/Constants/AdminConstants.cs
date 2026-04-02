using static CleanArchitecture.Domain.SeedWork.Entity;

namespace CleanArchitecture.Domain.Shared.Constants;

public static class AdminConstants
{
    public static readonly Guid Id = Guid.Parse("9f30e046-601e-41b4-933e-0282d8c3065d");

    public static readonly IdentityId IdentityId = new(Id);

    public const string Email = "admin@system.com";
    public const string UserName = "sysadmin";
    public const string FirstName = "System";
    public const string LastName = "Admin";
}