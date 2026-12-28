using ApiKit.Abstractions;

namespace ApiKit.Entities;

public abstract class BaseEntity : IAuditableEntity
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}