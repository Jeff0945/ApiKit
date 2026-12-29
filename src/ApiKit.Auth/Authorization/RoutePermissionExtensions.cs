using ApiKit.Auth.Abstractions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace ApiKit.Auth.Authorization;

public static class RoutePermissionExtensions
{
    public static RouteHandlerBuilder RequirePermission(
        this RouteHandlerBuilder builder,
        string permission)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(permission);

        return builder
            .RequireAuthorization()
            .AddEndpointFilterFactory((factoryContext, next) =>
            {
                return async invocationContext =>
                {
                    var checker = invocationContext.HttpContext.RequestServices
                        .GetRequiredService<IPermissionChecker>();

                    var filter = new PermissionEndpointFilter(checker, permission);
                    return await filter.InvokeAsync(invocationContext, next);
                };
            });
    }
}