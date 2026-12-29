using ApiKit.Auth.Abstractions;
using Microsoft.AspNetCore.Http;

namespace ApiKit.Auth.Authorization;

public sealed class PermissionEndpointFilter(
    IPermissionChecker permissionChecker,
    string permission) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var user = context.HttpContext.User;
        if (user.Identity?.IsAuthenticated is not true) return Results.Unauthorized();

        var allowed = await permissionChecker.HasPermissionAsync(
            user,
            permission,
            context.HttpContext.RequestAborted);

        return allowed ? await next(context) : Results.Forbid();
    }
}