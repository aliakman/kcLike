using CleanArchitecture.Domain.RefreshTokens;
using CleanArchitecture.Domain.RefreshTokens.ValueObject;
using CleanArchitecture.Infrastructure.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitecture.Infrastructure.Configurations;

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");

        builder.HasKey(rt => rt.Id);
        builder.Property(rt => rt.Id)
            .HasConversion<IdentityIdConverter>();

        builder.Property(rt => rt.Token)
            .HasColumnName("Token")
            .HasConversion(
                token => token.Value,
                value => new RefreshTokenValue(value)
            )
            .HasMaxLength(200)
            .IsRequired();

        builder.HasIndex(rt => rt.Token).IsUnique();


        builder.Property(rt => rt.ExpirationDate)
            .HasColumnName("ExpirationDate")
            .HasConversion(
                date => date.Value,
                value => new RefreshTokenExpirationDate(value)
            )
            .IsRequired();


        builder.Property(rt => rt.CreatedByIp)
            .HasColumnName("CreatedByIp")
            .HasConversion(
                ip => ip.Value,
                value => new RefreshTokenIpAddress(value)
            )
            .HasMaxLength(45)
            .IsRequired();


        builder.Property(rt => rt.CreatedOn)
            .HasColumnName("CreatedOn")
            .HasColumnType("datetimeoffset")
            .IsRequired();


        builder.Property(rt => rt.RevokedOn)
            .HasColumnName("RevokedOn")
           .HasColumnType("datetimeoffset")
           .IsRequired(false);


        builder.Property(rt => rt.RevokedByIp)
           .HasColumnName("RevokedByIp")
           .HasConversion(
              ip => ip != null ? ip.Value : null,
             value => value != null ? new RefreshTokenIpAddress(value) : null
           )
           .HasMaxLength(45)
           .IsRequired(false);


        builder.Property(rt => rt.ReplacedByToken)
            .HasColumnName("ReplacedByToken")
            .HasConversion(
             rToken => rToken != null ? rToken.Value : null,
             value => value != null ? new RefreshTokenValue(value) : null
             )
             .IsRequired(false);


        builder.Property(rt => rt.ReasonRevoked)
            .HasColumnName("ReasonRevoked")
            .HasMaxLength(500)
            .IsRequired(false);


        builder.HasIndex("UserId");
    }
}