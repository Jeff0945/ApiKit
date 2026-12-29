namespace ApiKit.Auth.Models;

public sealed record TokenUser(
    Guid UserId,
    string Email,
    IReadOnlyList<string>? Roles = null,
    IReadOnlyList<string>? Permissions = null,
    IReadOnlyDictionary<string, string>? ExtraClaims = null);