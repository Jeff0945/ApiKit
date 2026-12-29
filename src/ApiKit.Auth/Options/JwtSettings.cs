namespace ApiKit.Auth.Options;

public sealed class JwtSettings
{
    public const string SectionName = "Auth:Jwt";

    public required string Issuer { get; init; }
    public required string Audience { get; init; }
    public required string Secret { get; init; }
    public int AccessTokenMinutes { get; init; } = 15;
}