using System.Linq.Expressions;
using ApiKit.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ApiKit.Persistence;

public static class ModelBuilderExtensions
{
    public static void ApplySoftDeleteQueryFilters(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (entityType.BaseType is not null ||
                !typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType))
                continue;

            var parameter = Expression.Parameter(entityType.ClrType, "entity");
            var deletedAt = Expression.Property(parameter, nameof(ISoftDeletable.DeletedAt));
            var isNotDeleted = Expression.Equal(
                deletedAt,
                Expression.Constant(null, typeof(DateTimeOffset?)));

            modelBuilder.Entity(entityType.ClrType)
                .HasQueryFilter(Expression.Lambda(isNotDeleted, parameter));
        }
    }

    public static void ApplySnakeCaseEnumConversions(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        foreach (var property in entityType.GetProperties())
        {
            // Respect explicit per-property overrides (e.g., storing a specific enum as int)
            if (property.GetValueConverter() is not null ||
                property.GetProviderClrType() is not null)
                continue;

            // Handles both Enum and nullable Enum?
            var enumType = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
            if (!enumType.IsEnum)
                continue;

            var converterType = typeof(SnakeCaseEnumConverter<>).MakeGenericType(enumType);
            var converter = (ValueConverter)Activator.CreateInstance(converterType)!;
            property.SetValueConverter(converter);
        }
    }
}