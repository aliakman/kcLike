using CleanArchitecture.Application.Abstractions.Services;
using CleanArchitecture.Domain.RefreshTokens;
using CleanArchitecture.Domain.Roles;
using CleanArchitecture.Domain.SeedWork;
using CleanArchitecture.Domain.Shared.Constants;
using CleanArchitecture.Domain.Users;
using CleanArchitecture.Infrastructure.Converters;
using CleanArchitecture.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Reflection;
using TS.MediatR;
using static CleanArchitecture.Domain.SeedWork.Entity;

namespace CleanArchitecture.Infrastructure.Context;

public sealed class AppDbContext(
    DbContextOptions<AppDbContext> options,
    ISender publisher,
    IUserContextService userContext) : DbContext(options), IUnitOfWork
{


    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        modelBuilder.ApplyGlobalFilters();
        base.OnModelCreating(modelBuilder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder
            .Properties<Entity.IdentityId>()
            .HaveConversion<IdentityIdConverter>();

        base.ConfigureConventions(configurationBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var Now = DateTimeOffset.Now;
        var currentUserId = userContext.GetUserId();
        var auditUserId = currentUserId != Guid.Empty ? currentUserId : AdminConstants.Id;

        IdentityId identityId = new(auditUserId);

        foreach (var entry in ChangeTracker.Entries<Entity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Property(nameof(Entity.CreatedAt)).CurrentValue = Now;
                    entry.Property(nameof(Entity.CreatedBy)).CurrentValue = identityId;
                    entry.Property(nameof(Entity.IsDeleted)).CurrentValue = false;
                    break;

                case EntityState.Modified:
                    if (entry.Property(p => p.IsDeleted).CurrentValue == true)
                    {
                        entry.Property(nameof(Entity.DeletedAt)).CurrentValue = Now;
                        entry.Property(nameof(Entity.DeletedBy)).CurrentValue = identityId;
                    }
                    else
                    {
                        entry.Property(nameof(Entity.UpdatedAt)).CurrentValue = Now;
                        entry.Property(nameof(Entity.UpdatedBy)).CurrentValue = identityId;
                    }

                    break;

                case EntityState.Deleted:
                    throw new ArgumentException("You cannot delete directly from the DB.");
            }
        }

        var result = await base.SaveChangesAsync(cancellationToken);
        await PublishDomainEventsAsync(cancellationToken);
        return result;
    }

    private async Task PublishDomainEventsAsync(CancellationToken cancellationToken)
    {
        var domainEntities = ChangeTracker
            .Entries<Entity>()
            .Where(x => x.Entity.DomainEvents.Any())
            .ToList();

        var domainEvents = domainEntities
            .SelectMany(x => x.Entity.DomainEvents)
            .ToList();

        domainEntities.ForEach(entity => entity.Entity.ClearDomainEvents());

        foreach (var domainEvent in domainEvents)
        {
            await publisher.Publish(domainEvent, cancellationToken);
        }
    }
}
