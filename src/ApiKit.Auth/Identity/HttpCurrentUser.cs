using System.Security.Claims;
using ApiKit.Abstractions;
using ApiKit.Auth.Claims;
using Microsoft.AspNetCore.Http;

namespace ApiKit.Auth.Identity;

public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? User => accessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated is true;

    public Guid? UserId
    {
        get
        {
            var raw = User?.FindFirstValue(AuthClaimTypes.Subject)
                      ?? User?.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(raw, out var id) ? id : null;
        }
    }

    public string? Email =>
        User?.FindFirstValue(AuthClaimTypes.Email)
        ?? User?.FindFirstValue(ClaimTypes.Email);
}