using ApiKit.Pagination;
using Microsoft.AspNetCore.Http;

namespace ApiKit.Responses;

public static class ApiResults
{
    public static IResult Ok<T>(T data, string? message = null)
    {
        return Results.Ok(new ApiResponse<T>(data, message));
    }

    public static IResult Created<T>(string location, T data, string? message = null)
    {
        return Results.Created(location, new ApiResponse<T>(data, message));
    }

    public static IResult Paged<T>(PagedResponse<T> paged)
    {
        return Results.Ok(paged);
    }

    public static IResult NoContent()
    {
        return Results.NoContent();
    }
}