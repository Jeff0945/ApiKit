using System.Text;
using ApiKit.Abstractions;
using ApiKit.Auth.Abstractions;
using ApiKit.Auth.Authorization;
using ApiKit.Auth.Claims;
using ApiKit.Auth.Identity;
using ApiKit.Auth.Options;
using ApiKit.Auth.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;

namespace ApiKit.Auth.Bootstrap;

public static class AuthExtensions
{
    public static IServiceCollection AddApiKitAuth(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<Argon2Settings>(configuration.GetSection(Argon2Settings.SectionName));
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

        var jwt = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
                  ?? throw new InvalidOperationException("Missing 'Auth:Jwt' configuration section.");

        var keyBytes = Encoding.UTF8.GetBytes(jwt.Secret);
        if (keyBytes.Length < 32)
            throw new InvalidOperationException(
                "'Auth:Jwt:Secret' must be at least 32 bytes (256 bits) for HMAC-SHA256.");

        services.TryAddSingleton<IPasswordHasher, Argon2PasswordHasher>();
        services.TryAddSingleton<ITokenService, JwtTokenService>();
        services.TryAddScoped<IPermissionChecker, ClaimsPermissionChecker>();
        services.AddHttpContextAccessor();
        services.TryAddScoped<ICurrentUser, HttpCurrentUser>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                    NameClaimType = AuthClaimTypes.Subject,
                    RoleClaimType = AuthClaimTypes.Role,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

        services.AddAuthorization();

        return services;
    }

    public static WebApplication UseApiKitAuth(this WebApplication app)
    {
        app.UseAuthentication();
        app.UseAuthorization();
        return app;
    }
}