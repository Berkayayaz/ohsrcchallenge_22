// ═══════════════════════════════════════════════════════════════════════════
//  OHS Resource Center — Coding Challenge
//  Run with:  dotnet run --project OHSRCChallenge.App
// ═══════════════════════════════════════════════════════════════════════════

using Microsoft.EntityFrameworkCore;
using OHSRCChallenge.App.Data;
using OHSRCChallenge.App.Data.Entities;
using OHSRCChallenge.App.Models;
using OHSRCChallenge.App.Repositories.Implementations;
using OHSRCChallenge.App.Services;

Console.WriteLine("╔══════════════════════════════════════════════════╗");
Console.WriteLine("║   OHS Resource Center — Coding Challenge         ║");
Console.WriteLine("╚══════════════════════════════════════════════════╝");
Console.WriteLine();

var service = new CommitteeAnalysisService();

var memberships = new List<CommitteeMembership>
{
    // Alice — 3 active committees
    new() { UserId = 1, UserName = "Alice", CommitteeId = 10, CommitteeName = "Health & Safety",  IsActive = true  },
    new() { UserId = 1, UserName = "Alice", CommitteeId = 11, CommitteeName = "Finance Review",    IsActive = true  },
    new() { UserId = 1, UserName = "Alice", CommitteeId = 12, CommitteeName = "Audit Committee",   IsActive = true  },

    // Bob — 1 active, 1 inactive
    new() { UserId = 2, UserName = "Bob",   CommitteeId = 10, CommitteeName = "Health & Safety",  IsActive = true  },
    new() { UserId = 2, UserName = "Bob",   CommitteeId = 13, CommitteeName = "Policy Review",     IsActive = false },

    // Carol — 4 active committees
    new() { UserId = 3, UserName = "Carol", CommitteeId = 10, CommitteeName = "Health & Safety",  IsActive = true  },
    new() { UserId = 3, UserName = "Carol", CommitteeId = 11, CommitteeName = "Finance Review",    IsActive = true  },
    new() { UserId = 3, UserName = "Carol", CommitteeId = 14, CommitteeName = "Risk Management",   IsActive = true  },
    new() { UserId = 3, UserName = "Carol", CommitteeId = 15, CommitteeName = "Governance Board",  IsActive = true  },

    // David — 2 active committees
    new() { UserId = 4, UserName = "David", CommitteeId = 12, CommitteeName = "Audit Committee",   IsActive = true  },
    new() { UserId = 4, UserName = "David", CommitteeId = 14, CommitteeName = "Risk Management",   IsActive = true  },

    // Eve — 3 active committees (same count as Alice — should sort after Alice alphabetically)
    new() { UserId = 5, UserName = "Eve",   CommitteeId = 11, CommitteeName = "Finance Review",    IsActive = true  },
    new() { UserId = 5, UserName = "Eve",   CommitteeId = 13, CommitteeName = "Policy Review",     IsActive = true  },
    new() { UserId = 5, UserName = "Eve",   CommitteeId = 15, CommitteeName = "Governance Board",  IsActive = true  },
};

// ── Part 1 ────────────────────────────────────────────────────────────────
Console.WriteLine("─── Part 1: Members in more than 2 active committees ────────────────────");
Console.WriteLine();
try
{
    var overloaded = service.FindOvercommittedMembers(memberships, threshold: 2);
    if (!overloaded.Any())
        Console.WriteLine("  (no results — check your implementation)");
    else
        foreach (var m in overloaded)
        {
            Console.WriteLine($"  {m.UserName} ({m.ActiveCommitteeCount} committees):");
            foreach (var c in m.Committees) Console.WriteLine($"    - {c}");
            Console.WriteLine();
        }
}
catch (NotImplementedException)
{
    Console.WriteLine("  ⚠  FindOvercommittedMembers not implemented yet.");
    Console.WriteLine();
}

// Expected:
//   Carol (4): Health & Safety, Finance Review, Risk Management, Governance Board
//   Alice (3): Health & Safety, Finance Review, Audit Committee
//   Eve   (3): Finance Review, Policy Review, Governance Board

// ── Part 2 ────────────────────────────────────────────────────────────────
Console.WriteLine("─── Part 2: Shared committees — Alice (1) and Carol (3) ─────────────────");
Console.WriteLine();
try
{
    var shared = service.FindSharedCommittees(memberships, userIdA: 1, userIdB: 3);
    if (!shared.Any())
        Console.WriteLine("  (no shared committees or not implemented yet)");
    else
        shared.ForEach(name => Console.WriteLine($"  - {name}"));
}
catch (NotImplementedException)
{
    Console.WriteLine("  ⚠  FindSharedCommittees not implemented yet.");
}

// Expected:
//   - Finance Review
//   - Health & Safety

Console.WriteLine();

// ── Part 3: Repository layer ──────────────────────────────────────────────
Console.WriteLine("─── Part 3: Repository layer (EF Core in-memory) ────────────────────────");
Console.WriteLine();

var options = new DbContextOptionsBuilder<OhsDbContext>()
    .UseInMemoryDatabase("OHSRCChallenge_Demo")
    .Options;

IDbContextFactory<OhsDbContext> factory = new DemoDbContextFactory(options);

// Seed data
await using (var ctx = factory.CreateDbContext())
{
    ctx.Committees.AddRange(
        new CommitteeEntity
        {
            CommitteeId = 1, Name = "Finance Review",  Description = "Quarterly finance review",
            IsActive = true, IsDeleted = false, CreateBy = 1,
            CreateTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            LastUpdateBy = 1, LastUpdateTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        },
        new CommitteeEntity
        {
            CommitteeId = 2, Name = "Health & Safety", Description = "Safety committee",
            IsActive = true, IsDeleted = false, CreateBy = 1,
            CreateTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            LastUpdateBy = 1, LastUpdateTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        },
        new CommitteeEntity
        {
            CommitteeId = 3, Name = "Audit Committee", Description = "Internal audit",
            IsActive = true, IsDeleted = false, CreateBy = 1,
            CreateTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            LastUpdateBy = 1, LastUpdateTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        },
        new CommitteeEntity
        {
            CommitteeId = 4, Name = "Legacy Committee", Description = "Already deleted",
            IsActive = false, IsDeleted = true, CreateBy = 1,
            CreateTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            LastUpdateBy = 1, LastUpdateTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            DeleteBy = 99, DeleteTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        }
    );
    await ctx.SaveChangesAsync();
}

var repo = new CommitteeRepository(factory);

try
{
    var active = await repo.GetAllActiveAsync();
    Console.WriteLine($"  GetAllActiveAsync      → {active.Count} active committees (expected: 3)");
    active.ForEach(c => Console.WriteLine($"    - {c.Name}"));
    Console.WriteLine();

    var found   = await repo.GetActiveByIdAsync(1);
    Console.WriteLine($"  GetActiveByIdAsync(1)  → {found?.Name ?? "null"} (expected: Finance Review)");

    var deleted = await repo.GetActiveByIdAsync(4);
    Console.WriteLine($"  GetActiveByIdAsync(4)  → {(deleted == null ? "null  ✓ correctly excluded (soft-deleted)" : deleted.Name + "  ✗ should be null")}");
    Console.WriteLine();

    var softDel = await repo.SoftDeleteAsync(committeeId: 3, deletedBy: 42);
    Console.WriteLine($"  SoftDeleteAsync(3)     → {softDel} (expected: true)");

    var afterDel = await repo.GetAllActiveAsync();
    Console.WriteLine($"  GetAllActiveAsync after delete → {afterDel.Count} (expected: 2)");

    var again = await repo.SoftDeleteAsync(committeeId: 3, deletedBy: 42);
    Console.WriteLine($"  SoftDeleteAsync(3) again      → {again}  (expected: false)");
}
catch (NotImplementedException)
{
    Console.WriteLine("  ⚠  Repository methods not implemented yet.");
    Console.WriteLine("     Complete GenericRepository and CommitteeRepository to see results.");
}

Console.WriteLine();
Console.WriteLine("─────────────────────────────────────────────────────────────────────────");
Console.WriteLine("  Run tests:  dotnet test");
Console.WriteLine("─────────────────────────────────────────────────────────────────────────");

// Helper — only used in Program.cs demo
public class DemoDbContextFactory(DbContextOptions<OhsDbContext> options)
    : IDbContextFactory<OhsDbContext>
{
    public OhsDbContext CreateDbContext() => new(options);
}
