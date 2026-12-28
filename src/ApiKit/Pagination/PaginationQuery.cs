namespace ApiKit.Pagination;

public sealed record PaginationQuery(int Page = 1, int PerPage = 15);