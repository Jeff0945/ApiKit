using ApiKit.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiKit.Persistence;

public abstract class SoftDeletableEntityConfiguration<TEntity> : BaseEntityConfiguration<TEntity>
    where TEntity : SoftDeletableEntity
{
    public override void Configure(EntityTypeBuilder<TEntity> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.DeletedAt)
            .IsRequired(false);

        builder.HasIndex(x => x.DeletedAt);
    }
}