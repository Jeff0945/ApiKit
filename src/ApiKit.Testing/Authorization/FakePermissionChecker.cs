using System.Security.Claims;
using ApiKit.Auth.Abstractions;

namespace ApiKit.Testing.Authorization;

public sealed class FakePermissionChecker : IPermissionChecker
{
    private readonly HashSet<string> _granted = new(StringComparer.Ordinal);

    public Task<bool> HasPermissionAsync(
        ClaimsPrincipal user,
        string permission,
        CancellationToken ct = default)
    {
        return Task.FromResult(_granted.Contains(permission));
    }

    public FakePermissionChecker Grant(params string[] permissions)
    {
        foreach (var permission in permissions)
            _granted.Add(permission);

        return this;
    }

    public FakePermissionChecker Clear()
    {
        _granted.Clear();
        return this;
    }
}