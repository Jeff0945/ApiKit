using ApiKit.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace ApiKit.Persistence;

public static class ChangeTrackerExtensions
{
    public static void ApplyAuditAndSoftDelete(
        this ChangeTracker changeTracker,
        TimeProvider timeProvider)
    {
        var now = timeProvider.GetUtcNow();

        foreach (var entry in changeTracker.Entries())
        {
            if (entry is { State: EntityState.Deleted, Entity: ISoftDeletable softDeletable })
            {
                entry.State = EntityState.Modified;
                softDeletable.DeletedAt = now;

                if (entry.Entity is IAuditableEntity deletedAuditable) deletedAuditable.UpdatedAt = now;

                continue;
            }

            if (entry.Entity is not IAuditableEntity auditable)
                continue;

            if (entry.State == EntityState.Added)
            {
                auditable.CreatedAt = now;
                auditable.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(nameof(IAuditableEntity.CreatedAt)).IsModified = false;
                auditable.UpdatedAt = now;
            }
        }
    }
}