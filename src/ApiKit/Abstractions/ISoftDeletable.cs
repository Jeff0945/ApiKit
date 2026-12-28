namespace ApiKit.Abstractions;

public interface ISoftDeletable
{
    DateTimeOffset? DeletedAt { get; set; }
}