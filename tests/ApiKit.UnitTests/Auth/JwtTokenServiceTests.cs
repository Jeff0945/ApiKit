using ApiKit.Auth.Claims;
using ApiKit.Auth.Models;
using ApiKit.Auth.Options;
using ApiKit.Auth.Security;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Microsoft.IdentityModel.JsonWebTokens;
using Shouldly;

namespace ApiKit.UnitTests.Auth;

public sealed class JwtTokenServiceTests
{
    [Fact]
    public void CreateAccessToken_embeds_expected_claims_and_expiration()
    {
        var now = new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);
        var clock = new FakeTimeProvider(now);
        var settings = new JwtSettings
        {
            Issuer = "api-kit-tests",
            Audience = "api-kit-clients",
            Secret = "this-is-a-test-secret-with-more-than-32-bytes!",
            AccessTokenMinutes = 15
        };

        var service = new JwtTokenService(Options.Create(settings), clock);
        var userId = Guid.CreateVersion7();
        var user = new TokenUser(
            userId,
            "user@example.com",
            ["admin"],
            ["posts.read", "posts.publish"]);

        var tokenString = service.CreateAccessToken(user);
        var token = new JsonWebTokenHandler().ReadJsonWebToken(tokenString);

        token.Issuer.ShouldBe(settings.Issuer);
        token.Audiences.ShouldContain(settings.Audience);
        token.GetClaim(AuthClaimTypes.Subject).Value.ShouldBe(userId.ToString());
        token.GetClaim(AuthClaimTypes.Email).Value.ShouldBe("user@example.com");
        token.Claims.Where(c => c.Type == AuthClaimTypes.Permission)
            .Select(c => c.Value)
            .ShouldBe(["posts.read", "posts.publish"], true);
        token.ValidTo.ShouldBe(now.AddMinutes(15).UtcDateTime);
    }
}