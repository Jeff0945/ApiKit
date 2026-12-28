using ApiKit.Abstractions;

namespace ApiKit.Entities;

public abstract class SoftDeletableEntity : BaseEntity, ISoftDeletable
{
    public DateTimeOffset? DeletedAt { get; set; }
}