using CleanArchitecture.Domain.Roles;
using CleanArchitecture.Domain.Roles.ValueObject;
using CleanArchitecture.Infrastructure.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitecture.Infrastructure.Configurations;

public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .HasConversion<IdentityIdConverter>();

        builder.Property(r => r.Name)
            .HasConversion(
                name => name.Value,
                value => new RoleName(value)
            )
            .HasColumnName("Name")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(r => r.Name).IsUnique();
    }
}
