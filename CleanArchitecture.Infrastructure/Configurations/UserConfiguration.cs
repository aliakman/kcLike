using CleanArchitecture.Domain.Users;
using CleanArchitecture.Domain.Users.ValueObject;
using CleanArchitecture.Infrastructure.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitecture.Infrastructure.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id)
            .HasConversion<IdentityIdConverter>();

        builder.Property(u => u.UserName)
           .HasColumnName("UserName")
           .HasConversion(
               name => name.Value,
               value => new UserName(value)
           )
           .HasMaxLength(50)
           .IsRequired();
        builder.HasIndex(u => u.UserName)
           .IsUnique()
           .HasFilter("[IsDeleted] = 0");


        builder.Property(u => u.UserEmail)
            .HasColumnName("Email")
            .HasConversion(
                email => email.Value,
                value => new UserEmail(value)
            )
            .HasMaxLength(150)
            .IsRequired();
        builder.HasIndex(u => u.UserEmail)
          .IsUnique()
          .HasFilter("[IsDeleted] = 0");


        builder.Property(u => u.UserFirstName)
            .HasColumnName("FirstName")
            .HasConversion(
                name => name.Value,
                value => new UserFirstName(value)
            )
            .HasMaxLength(50)
            .IsRequired();


        builder.Property(u => u.UserLastName)
            .HasColumnName("LastName")
            .HasConversion(
                name => name.Value,
                value => new UserLastName(value)
            )
            .HasMaxLength(50)
            .IsRequired();


        builder.OwnsOne(u => u.UserPassword, passwordBuilder =>
        {
            passwordBuilder.Property(p => p.PasswordHash)
                .HasColumnName("PasswordHash")
                .IsRequired();

            passwordBuilder.Property(p => p.PasswordSalt)
                .HasColumnName("PasswordSalt")
                .IsRequired();
        });


        builder.HasMany(u => u.RefreshTokens)
            .WithOne()
            .HasForeignKey("UserId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(u => u.Roles)
            .WithMany()
            .UsingEntity(join => join.ToTable("UserRoles"));
    }
}
