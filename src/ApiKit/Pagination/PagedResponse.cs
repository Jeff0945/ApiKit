namespace ApiKit.Pagination;

public sealed record PagedResponse<T>(IReadOnlyList<T> Data, PaginationMeta Meta);