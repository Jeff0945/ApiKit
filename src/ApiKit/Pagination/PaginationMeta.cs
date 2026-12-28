namespace ApiKit.Pagination;

public sealed record PaginationMeta(int Page, int PerPage, int Total, int TotalPages);