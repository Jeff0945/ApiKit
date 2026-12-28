using ApiKit.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace ApiKit.Persistence;

public static class SoftDeleteQueryExtensions
{
    public static IQueryable<T> IncludeDeleted<T>(this IQueryable<T> query)
        where T : class, ISoftDeletable
    {
        return query.IgnoreQueryFilters();
    }

    public static IQueryable<T> OnlyDeleted<T>(this IQueryable<T> query)
        where T : class, ISoftDeletable
    {
        return query.IgnoreQueryFilters().Where(x => x.DeletedAt != null);
    }
}