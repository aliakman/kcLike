using CleanArchitecture.Domain.Roles;
using CleanArchitecture.Domain.Roles.ValueObject;
using CleanArchitecture.Domain.Shared.Constants;
using CleanArchitecture.Domain.Users;
using CleanArchitecture.Domain.Users.ValueObject;
using CleanArchitecture.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Persistences;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.MigrateAsync();

        if (!await context.Roles.AnyAsync())
        {
            await context.Roles.AddRangeAsync(
                new Role(new RoleName(RoleConstants.Admin)),
                new Role(new RoleName(RoleConstants.Member))
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Users.AnyAsync(u => u.Id == AdminConstants.IdentityId))
        {
            var adminUser = User.CreateAdmin(
                new UserPassword("Admin123*")
            );

            var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == RoleConstants.Admin);
            if (adminRole != null)
            {
                adminUser.AssignRole(adminRole);
            }

            await context.Users.AddAsync(adminUser);
            await context.SaveChangesAsync();
        }
    }
}
