using Microsoft.EntityFrameworkCore;

namespace ApiKit.Persistence;

public abstract class AppDbContextBase(
    DbContextOptions options,
    TimeProvider? timeProvider = null) : DbContext(options)
{
    private readonly TimeProvider _timeProvider = timeProvider ?? TimeProvider.System;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
        modelBuilder.ApplySoftDeleteQueryFilters();
        modelBuilder.ApplySnakeCaseEnumConversions();
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ChangeTracker.ApplyAuditAndSoftDelete(_timeProvider);
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ChangeTracker.ApplyAuditAndSoftDelete(_timeProvider);
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }
}