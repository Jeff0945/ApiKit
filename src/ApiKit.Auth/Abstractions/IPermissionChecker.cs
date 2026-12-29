using System.Security.Claims;

namespace ApiKit.Auth.Abstractions;

public interface IPermissionChecker
{
    Task<bool> HasPermissionAsync(
        ClaimsPrincipal user,
        string permission,
        CancellationToken ct = default);
}