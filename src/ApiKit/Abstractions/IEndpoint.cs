using Microsoft.AspNetCore.Routing;

namespace ApiKit.Abstractions;

public interface IEndpoint
{
    void Map(IEndpointRouteBuilder app);
}