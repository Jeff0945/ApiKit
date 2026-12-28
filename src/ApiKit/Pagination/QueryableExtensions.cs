using Microsoft.EntityFrameworkCore;

namespace ApiKit.Pagination;

public static class QueryableExtensions
{
    public static async Task<PagedResponse<T>> ToPagedResponseAsync<T>(
        this IQueryable<T> query,
        PaginationQuery pagination,
        CancellationToken ct = default)
    {
        var page = Math.Max(pagination.Page, 1);
        var perPage = Math.Clamp(pagination.PerPage, 1, 100);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * perPage)
            .Take(perPage)
            .ToListAsync(ct);

        var totalPages = (int)Math.Ceiling(total / (double)perPage);

        return new PagedResponse<T>(items, new PaginationMeta(page, perPage, total, totalPages));
    }
}