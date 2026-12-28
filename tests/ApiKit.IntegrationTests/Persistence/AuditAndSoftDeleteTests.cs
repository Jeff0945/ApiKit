using ApiKit.Entities;
using ApiKit.IntegrationTests.Infrastructure;
using ApiKit.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Time.Testing;
using Npgsql;
using Respawn;
using Shouldly;

namespace ApiKit.IntegrationTests.Persistence;

public sealed class AuditAndSoftDeleteTests : IAsyncLifetime
{
    private readonly string _connectionString = TestDatabase.GetConnectionString();
    private FakeTimeProvider _clock = null!;
    private TestDbContext _db = null!;
    private Respawner _respawner = null!;

    public async ValueTask InitializeAsync()
    {
        _clock = new FakeTimeProvider(new DateTimeOffset(2026, 1, 1, 10, 0, 0, TimeSpan.Zero));
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseNpgsql(_connectionString)
            .UseSnakeCaseNamingConvention()
            .Options;

        _db = new TestDbContext(options, _clock);
        await _db.Database.EnsureCreatedAsync();

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        _respawner = await Respawner.CreateAsync(conn, new RespawnerOptions
        {
            DbAdapter = DbAdapter.Postgres,
            SchemasToInclude = ["public"],
            TablesToIgnore = ["__EFMigrationsHistory"]
        });
    }

    public async ValueTask DisposeAsync()
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync();
        await _respawner.ResetAsync(conn);

        await _db.DisposeAsync();
    }

    [Fact]
    public async Task Base_entity_hard_deletes_and_tracks_audit_timestamps()
    {
        var item = new HardDeletedItem { Name = "First" };
        _db.HardDeletedItems.Add(item);
        await _db.SaveChangesAsync(TestContext.Current.CancellationToken);

        var createdAt = item.CreatedAt;
        createdAt.ShouldBe(_clock.GetUtcNow());
        item.UpdatedAt.ShouldBe(createdAt);

        _clock.Advance(TimeSpan.FromMinutes(10));
        item.Name = "Updated";
        await _db.SaveChangesAsync(TestContext.Current.CancellationToken);

        item.CreatedAt.ShouldBe(createdAt);
        item.UpdatedAt.ShouldBe(_clock.GetUtcNow());

        _db.HardDeletedItems.Remove(item);
        await _db.SaveChangesAsync(TestContext.Current.CancellationToken);

        (await _db.HardDeletedItems.ToListAsync(cancellationToken: TestContext.Current.CancellationToken)).ShouldBeEmpty();
    }

    [Fact]
    public async Task Soft_deletable_entity_sets_deleted_at_and_stores_snake_case_enum()
    {
        var item = new SoftDeletedItem { Name = "Draft Post", Status = ItemStatus.InProgress };
        _db.SoftDeletedItems.Add(item);
        await _db.SaveChangesAsync(TestContext.Current.CancellationToken);

        // Confirm raw PostgreSQL column value is snake_case
        var rawStatus = await _db.Database
            .SqlQueryRaw<string>("SELECT status AS \"Value\" FROM soft_deleted_items LIMIT 1")
            .SingleAsync(cancellationToken: TestContext.Current.CancellationToken);
        rawStatus.ShouldBe("in_progress");

        _clock.Advance(TimeSpan.FromMinutes(5));
        _db.SoftDeletedItems.Remove(item);
        await _db.SaveChangesAsync(TestContext.Current.CancellationToken);

        (await _db.SoftDeletedItems.ToListAsync(cancellationToken: TestContext.Current.CancellationToken)).ShouldBeEmpty();
        (await _db.SoftDeletedItems.IncludeDeleted().ToListAsync(cancellationToken: TestContext.Current.CancellationToken)).Count.ShouldBe(1);
        (await _db.SoftDeletedItems.OnlyDeleted().SingleAsync(cancellationToken: TestContext.Current.CancellationToken)).DeletedAt.ShouldBe(_clock.GetUtcNow());
    }

    private enum ItemStatus
    {
        Draft,
        InProgress
    }

    private sealed class HardDeletedItem : BaseEntity
    {
        public required string Name { get; set; }
    }

    private sealed class SoftDeletedItem : SoftDeletableEntity
    {
        public required string Name { get; set; }
        public ItemStatus Status { get; set; } = ItemStatus.Draft;
    }

    private sealed class HardDeletedItemConfiguration : BaseEntityConfiguration<HardDeletedItem>
    {
        public override void Configure(EntityTypeBuilder<HardDeletedItem> builder)
        {
            base.Configure(builder);
            builder.ToTable("hard_deleted_items");
            builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        }
    }

    private sealed class SoftDeletedItemConfiguration : SoftDeletableEntityConfiguration<SoftDeletedItem>
    {
        public override void Configure(EntityTypeBuilder<SoftDeletedItem> builder)
        {
            base.Configure(builder);
            builder.ToTable("soft_deleted_items");
            builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        }
    }

    private sealed class TestDbContext(DbContextOptions options, TimeProvider timeProvider)
        : AppDbContextBase(options, timeProvider)
    {
        public DbSet<HardDeletedItem> HardDeletedItems => Set<HardDeletedItem>();
        public DbSet<SoftDeletedItem> SoftDeletedItems => Set<SoftDeletedItem>();
    }
}