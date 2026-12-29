using System.Security.Claims;
using ApiKit.Auth.Abstractions;
using ApiKit.Auth.Claims;

namespace ApiKit.Auth.Authorization;

public sealed class ClaimsPermissionChecker : IPermissionChecker
{
    public Task<bool> HasPermissionAsync(
        ClaimsPrincipal user,
        string permission,
        CancellationToken ct = default)
    {
        var hasPermission = user.FindAll(AuthClaimTypes.Permission)
            .Any(claim => string.Equals(claim.Value, permission, StringComparison.Ordinal));

        return Task.FromResult(hasPermission);
    }
}