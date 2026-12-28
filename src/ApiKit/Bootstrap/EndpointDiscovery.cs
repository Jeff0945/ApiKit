using System.Reflection;
using ApiKit.Abstractions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace ApiKit.Bootstrap;

public static class EndpointDiscovery
{
    public static WebApplication MapDiscoveredEndpoints(
        this WebApplication app,
        Assembly appAssembly,
        string prefix = "/api/v1")
    {
        IEndpointRouteBuilder target = string.IsNullOrWhiteSpace(prefix)
            ? app
            : app.MapGroup(prefix);

        var endpointTypes = appAssembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false }
                        && typeof(IEndpoint).IsAssignableFrom(t));

        foreach (var type in endpointTypes)
        {
            var endpoint = (IEndpoint)Activator.CreateInstance(type)!;
            endpoint.Map(target);
        }

        return app;
    }
}