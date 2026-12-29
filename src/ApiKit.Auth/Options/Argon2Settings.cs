namespace ApiKit.Auth.Options;

public sealed class Argon2Settings
{
    public const string SectionName = "Auth:Argon2";

    // OWASP recommended minimums for Argon2id (tune upward for production hardware)
    public int MemoryCostKiB { get; init; } = 19 * 1024; // 19 MiB
    public int TimeCost { get; init; } = 2; // iterations
    public int Lanes { get; init; } = 1; // fixed, never tied to CPU core count
    public int SaltLength { get; init; } = 16;
    public int HashLength { get; init; } = 32;
}