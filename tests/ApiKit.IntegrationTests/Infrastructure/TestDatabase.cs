using Npgsql;

namespace ApiKit.IntegrationTests.Infrastructure;

public static class TestDatabase
{
    private const string DefaultConnectionString =
        "Host=localhost;Port=5432;Database=apikit_test;Username=postgres;Password=";

    public static string GetConnectionString()
    {
        var connectionString = Environment.GetEnvironmentVariable("TEST_DATABASE_URL")
                               ?? DefaultConnectionString;

        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        if (string.IsNullOrWhiteSpace(builder.Database) ||
            !builder.Database.Contains("test", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                $"Refusing to run integration tests against '{builder.Database}'. " +
                "The database name must contain 'test' to prevent accidental data loss.");

        return connectionString;
    }
}