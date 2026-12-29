using ApiKit.Auth.Options;
using ApiKit.Auth.Security;
using Microsoft.Extensions.Options;
using Shouldly;

namespace ApiKit.UnitTests.Auth;

public sealed class Argon2PasswordHasherTests
{
    private readonly Argon2PasswordHasher _hasher = new(Options.Create(new Argon2Settings()));

    [Fact]
    public void Hash_produces_argon2id_phc_string_and_verifies()
    {
        var hash = _hasher.Hash("SuperSecret123!");

        hash.ShouldStartWith("$argon2id$");
        _hasher.Verify("SuperSecret123!", hash).ShouldBeTrue();
        _hasher.Verify("WrongPassword!", hash).ShouldBeFalse();
    }

    [Fact]
    public void Same_password_produces_different_salted_hashes()
    {
        var hash1 = _hasher.Hash("SuperSecret123!");
        var hash2 = _hasher.Hash("SuperSecret123!");

        hash1.ShouldNotBe(hash2);
    }

    [Fact]
    public void Verify_returns_false_for_empty_inputs()
    {
        _hasher.Verify("", "$argon2id$fake").ShouldBeFalse();
        _hasher.Verify("password", "").ShouldBeFalse();
    }
}