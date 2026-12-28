namespace ApiKit.Responses;

public sealed record ApiResponse<T>(T Data, string? Message = null);