namespace OHSRCChallenge.Tests;

using Microsoft.EntityFrameworkCore;
using OHSRCChallenge.App.Data;
using OHSRCChallenge.App.Data.Entities;
using OHSRCChallenge.App.Repositories.Implementations;

/// <summary>
/// Repository tests using EF Core in-memory database.
/// Each test uses a unique database name to ensure full isolation.
///
/// CANDIDATE: Implement CommitteeRepository and GenericRepository to make these pass.
/// Run with:  dotnet test
/// </summary>
public class CommitteeRepositoryTests
{
    // ── Helper: create a fresh in-memory factory per test ────────────────
    private static IDbContextFactory<OhsDbContext> CreateFactory(string dbName)
    {
        var options = new DbContextOptionsBuilder<OhsDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new TestDbContextFactory(options);
    }

    // ── Helper: seed a committee entity into the given factory ───────────
    private static async Task<CommitteeEntity> SeedAsync(
        IDbContextFactory<OhsDbContext> factory,
        int id, string name, bool isDeleted = false, bool isActive = true)
    {
        var entity = new CommitteeEntity
        {
            CommitteeId          = id,
            Name                 = name,
            Description          = $"Description for {name}",
            IsActive             = isActive,
            IsDeleted            = isDeleted,
            CreateBy             = 1,
            CreateTimestamp      = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            LastUpdateBy         = 1,
            LastUpdateTimestamp  = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            DeleteBy             = isDeleted ? 99 : null,
            DeleteTimestamp      = isDeleted ? DateTimeOffset.UtcNow.ToUnixTimeSeconds() : null,
        };

        await using var ctx = factory.CreateDbContext();
        ctx.Committees.Add(entity);
        await ctx.SaveChangesAsync();
        return entity;
    }

    // ════════════════════════════════════════════════════════════════════
    // GetAllActiveAsync
    // ════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task GetAllActiveAsync_ReturnsOnlyNonDeletedCommittees()
    {
        var factory = CreateFactory(nameof(GetAllActiveAsync_ReturnsOnlyNonDeletedCommittees));
        await SeedAsync(factory, 1, "Active Committee A");
        await SeedAsync(factory, 2, "Active Committee B");
        await SeedAsync(factory, 3, "Deleted Committee", isDeleted: true);

        var repo   = new CommitteeRepository(factory);
        var result = await repo.GetAllActiveAsync();

        Assert.Equal(2, result.Count);
        Assert.DoesNotContain(result, c => c.Name == "Deleted Committee");
    }

    [Fact]
    public async Task GetAllActiveAsync_ReturnsEmpty_WhenAllDeleted()
    {
        var factory = CreateFactory(nameof(GetAllActiveAsync_ReturnsEmpty_WhenAllDeleted));
        await SeedAsync(factory, 1, "Deleted A", isDeleted: true);
        await SeedAsync(factory, 2, "Deleted B", isDeleted: true);

        var repo   = new CommitteeRepository(factory);
        var result = await repo.GetAllActiveAsync();

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllActiveAsync_OrdersResultsByNameAscending()
    {
        var factory = CreateFactory(nameof(GetAllActiveAsync_OrdersResultsByNameAscending));
        await SeedAsync(factory, 1, "Zoning Committee");
        await SeedAsync(factory, 2, "Audit Committee");
        await SeedAsync(factory, 3, "Finance Review");

        var repo   = new CommitteeRepository(factory);
        var result = await repo.GetAllActiveAsync();

        Assert.Equal(3, result.Count);
        Assert.Equal("Audit Committee",   result[0].Name);
        Assert.Equal("Finance Review",    result[1].Name);
        Assert.Equal("Zoning Committee",  result[2].Name);
    }

    // ════════════════════════════════════════════════════════════════════
    // GetActiveByIdAsync
    // ════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task GetActiveByIdAsync_ReturnsNull_WhenNotFound()
    {
        var factory = CreateFactory(nameof(GetActiveByIdAsync_ReturnsNull_WhenNotFound));
        var repo    = new CommitteeRepository(factory);

        var result = await repo.GetActiveByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetActiveByIdAsync_ReturnsNull_WhenAlreadyDeleted()
    {
        var factory = CreateFactory(nameof(GetActiveByIdAsync_ReturnsNull_WhenAlreadyDeleted));
        await SeedAsync(factory, 1, "Deleted Committee", isDeleted: true);

        var repo   = new CommitteeRepository(factory);
        var result = await repo.GetActiveByIdAsync(1);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetActiveByIdAsync_ReturnsCommittee_WhenActiveExists()
    {
        var factory = CreateFactory(nameof(GetActiveByIdAsync_ReturnsCommittee_WhenActiveExists));
        await SeedAsync(factory, 1, "Finance Review");

        var repo   = new CommitteeRepository(factory);
        var result = await repo.GetActiveByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Finance Review", result.Name);
    }

    // ════════════════════════════════════════════════════════════════════
    // SoftDeleteAsync
    // ════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task SoftDeleteAsync_ReturnsFalse_WhenCommitteeNotFound()
    {
        var factory = CreateFactory(nameof(SoftDeleteAsync_ReturnsFalse_WhenCommitteeNotFound));
        var repo    = new CommitteeRepository(factory);

        var result = await repo.SoftDeleteAsync(committeeId: 999, deletedBy: 1);

        Assert.False(result);
    }

    [Fact]
    public async Task SoftDeleteAsync_ReturnsFalse_WhenAlreadyDeleted()
    {
        var factory = CreateFactory(nameof(SoftDeleteAsync_ReturnsFalse_WhenAlreadyDeleted));
        await SeedAsync(factory, 1, "Already Deleted", isDeleted: true);

        var repo   = new CommitteeRepository(factory);
        var result = await repo.SoftDeleteAsync(committeeId: 1, deletedBy: 42);

        Assert.False(result);
    }

    [Fact]
    public async Task SoftDeleteAsync_ReturnsTrue_AndSetsAllRequiredFields()
    {
        var factory   = CreateFactory(nameof(SoftDeleteAsync_ReturnsTrue_AndSetsAllRequiredFields));
        var beforeTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        await SeedAsync(factory, 1, "Active Committee");

        var repo   = new CommitteeRepository(factory);
        var result = await repo.SoftDeleteAsync(committeeId: 1, deletedBy: 42);

        Assert.True(result);

        // Verify fields were set correctly in the database
        await using var ctx = factory.CreateDbContext();
        var entity = ctx.Committees.Find(1)!;

        Assert.True(entity.IsDeleted);
        Assert.Equal(42, entity.DeleteBy);
        Assert.True(entity.DeleteTimestamp >= beforeTime);
        Assert.Equal(42, entity.LastUpdateBy);
        Assert.True(entity.LastUpdateTimestamp >= beforeTime);
    }

    [Fact]
    public async Task SoftDeleteAsync_DoesNotHardDelete_RecordStillExistsInDatabase()
    {
        var factory = CreateFactory(nameof(SoftDeleteAsync_DoesNotHardDelete_RecordStillExistsInDatabase));
        await SeedAsync(factory, 1, "Committee To Soft-Delete");

        var repo = new CommitteeRepository(factory);
        await repo.SoftDeleteAsync(committeeId: 1, deletedBy: 1);

        // The record must still exist in the DB — soft delete, not hard delete
        await using var ctx = factory.CreateDbContext();
        var entity = ctx.Committees.Find(1);
        Assert.NotNull(entity);        // record still exists
        Assert.True(entity.IsDeleted); // but flagged as deleted
    }

    [Fact]
    public async Task SoftDeleteAsync_ExcludesDeletedRecord_FromGetAllActiveAsync()
    {
        var factory = CreateFactory(nameof(SoftDeleteAsync_ExcludesDeletedRecord_FromGetAllActiveAsync));
        await SeedAsync(factory, 1, "Committee One");
        await SeedAsync(factory, 2, "Committee Two");

        var repo = new CommitteeRepository(factory);
        await repo.SoftDeleteAsync(committeeId: 1, deletedBy: 1);

        var active = await repo.GetAllActiveAsync();

        Assert.Single(active);
        Assert.Equal("Committee Two", active[0].Name);
    }

    // ════════════════════════════════════════════════════════════════════
    // GenericRepository — CreateAsync
    // ════════════════════════════════════════════════════════════════════

    [Fact]
    public async Task CreateAsync_PersistsEntityToDatabase()
    {
        var factory = CreateFactory(nameof(CreateAsync_PersistsEntityToDatabase));
        var repo    = new CommitteeRepository(factory);

        var newCommittee = new CommitteeEntity
        {
            CommitteeId         = 99,
            Name                = "New Test Committee",
            Description         = "Created via test",
            IsActive            = true,
            IsDeleted           = false,
            CreateBy            = 1,
            CreateTimestamp     = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            LastUpdateBy        = 1,
            LastUpdateTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
        };

        await repo.CreateAsync(newCommittee);

        // Verify it actually exists in the DB
        await using var ctx = factory.CreateDbContext();
        var found = ctx.Committees.Find(99);
        Assert.NotNull(found);
        Assert.Equal("New Test Committee", found.Name);
    }
}

// ── Helper factory for tests ──────────────────────────────────────────────
public class TestDbContextFactory(DbContextOptions<OhsDbContext> options)
    : IDbContextFactory<OhsDbContext>
{
    public OhsDbContext CreateDbContext() => new(options);
}
