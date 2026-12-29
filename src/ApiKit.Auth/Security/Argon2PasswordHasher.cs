using System.Security.Cryptography;
using System.Text;
using ApiKit.Auth.Abstractions;
using ApiKit.Auth.Options;
using Isopoh.Cryptography.Argon2;
using Microsoft.Extensions.Options;

namespace ApiKit.Auth.Security;

public sealed class Argon2PasswordHasher(IOptions<Argon2Settings> options) : IPasswordHasher
{
    private readonly Argon2Settings _settings = options.Value;

    public string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);

        var passwordBytes = Encoding.UTF8.GetBytes(password);

        try
        {
            var config = new Argon2Config
            {
                Type = Argon2Type.HybridAddressing, // Argon2id
                Version = Argon2Version.Nineteen,
                MemoryCost = _settings.MemoryCostKiB,
                TimeCost = _settings.TimeCost,
                Lanes = _settings.Lanes,
                Threads = _settings.Lanes,
                Salt = RandomNumberGenerator.GetBytes(_settings.SaltLength),
                HashLength = _settings.HashLength,
                Password = passwordBytes
            };

            return Argon2.Hash(config);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(passwordBytes);
        }
    }

    public bool Verify(string password, string encodedHash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(encodedHash))
            return false;

        return Argon2.Verify(encodedHash, password);
    }
}