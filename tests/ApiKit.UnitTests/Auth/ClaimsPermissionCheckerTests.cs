using System.Security.Claims;
using ApiKit.Auth.Authorization;
using ApiKit.Auth.Claims;
using Shouldly;

namespace ApiKit.UnitTests.Auth;

public sealed class ClaimsPermissionCheckerTests
{
    private readonly ClaimsPermissionChecker _checker = new();

    [Fact]
    public async Task Returns_true_only_when_exact_permission_claim_exists()
    {
        var identity = new ClaimsIdentity(
        [
            new Claim(AuthClaimTypes.Permission, "posts.read")
        ], "Bearer");

        var user = new ClaimsPrincipal(identity);

        (await _checker.HasPermissionAsync(
                user,
                "posts.read",
                TestContext.Current.CancellationToken))
            .ShouldBeTrue();
        (await _checker.HasPermissionAsync(
                user,
                "posts.publish",
                TestContext.Current.CancellationToken))
            .ShouldBeFalse();
    }
}