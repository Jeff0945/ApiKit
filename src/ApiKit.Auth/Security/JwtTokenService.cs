using System.Security.Claims;
using System.Text;
using ApiKit.Auth.Abstractions;
using ApiKit.Auth.Claims;
using ApiKit.Auth.Models;
using ApiKit.Auth.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ApiKit.Auth.Security;

public sealed class JwtTokenService(
    IOptions<JwtSettings> options,
    TimeProvider? timeProvider = null) : ITokenService
{
    private readonly JsonWebTokenHandler _handler = new();
    private readonly JwtSettings _settings = options.Value;
    private readonly TimeProvider _timeProvider = timeProvider ?? TimeProvider.System;

    public string CreateAccessToken(TokenUser user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var now = _timeProvider.GetUtcNow().UtcDateTime;

        var claims = new List<Claim>
        {
            new(AuthClaimTypes.Subject, user.UserId.ToString()),
            new(AuthClaimTypes.Email, user.Email),
            new(AuthClaimTypes.Jti, Guid.CreateVersion7().ToString())
        };

        if (user.Roles is not null) claims.AddRange(user.Roles.Select(role => new Claim(AuthClaimTypes.Role, role)));

        if (user.Permissions is not null)
            claims.AddRange(user.Permissions.Select(perm => new Claim(AuthClaimTypes.Permission, perm)));

        if (user.ExtraClaims is not null) claims.AddRange(user.ExtraClaims.Select(kv => new Claim(kv.Key, kv.Value)));

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _settings.Issuer,
            Audience = _settings.Audience,
            Subject = new ClaimsIdentity(claims),
            NotBefore = now,
            IssuedAt = now,
            Expires = now.AddMinutes(_settings.AccessTokenMinutes),
            SigningCredentials = credentials
        };

        return _handler.CreateToken(descriptor);
    }
}