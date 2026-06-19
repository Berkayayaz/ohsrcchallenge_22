namespace OHSRCChallenge.Tests;

using OHSRCChallenge.App.Models;
using OHSRCChallenge.App.Services;

/// <summary>
/// Unit tests for CommitteeAnalysisService.
///
/// CANDIDATE: All tests below currently throw NotImplementedException.
/// Implement CommitteeAnalysisService to make them pass.
/// Run with:  dotnet test
/// </summary>
public class CommitteeAnalysisServiceTests
{
    private readonly CommitteeAnalysisService _sut = new();

    // ── Shared sample data ────────────────────────────────────────────────
    private static List<CommitteeMembership> BuildSampleData() =>
    [
        new() { UserId = 1, UserName = "Alice", CommitteeId = 10, CommitteeName = "Health & Safety", IsActive = true  },
        new() { UserId = 1, UserName = "Alice", CommitteeId = 11, CommitteeName = "Finance Review",   IsActive = true  },
        new() { UserId = 1, UserName = "Alice", CommitteeId = 12, CommitteeName = "Audit Committee",  IsActive = true  },

        new() { UserId = 2, UserName = "Bob",   CommitteeId = 10, CommitteeName = "Health & Safety", IsActive = true  },
        new() { UserId = 2, UserName = "Bob",   CommitteeId = 13, CommitteeName = "Policy Review",    IsActive = false }, // inactive

        new() { UserId = 3, UserName = "Carol", CommitteeId = 10, CommitteeName = "Health & Safety", IsActive = true  },
        new() { UserId = 3, UserName = "Carol", CommitteeId = 11, CommitteeName = "Finance Review",   IsActive = true  },
        new() { UserId = 3, UserName = "Carol", CommitteeId = 14, CommitteeName = "Risk Management",  IsActive = true  },
        new() { UserId = 3, UserName = "Carol", CommitteeId = 15, CommitteeName = "Governance Board", IsActive = true  },

        new() { UserId = 4, UserName = "David", CommitteeId = 12, CommitteeName = "Audit Committee",  IsActive = true  },
        new() { UserId = 4, UserName = "David", CommitteeId = 14, CommitteeName = "Risk Management",  IsActive = true  },

        new() { UserId = 5, UserName = "Eve",   CommitteeId = 11, CommitteeName = "Finance Review",   IsActive = true  },
        new() { UserId = 5, UserName = "Eve",   CommitteeId = 13, CommitteeName = "Policy Review",    IsActive = true  },
        new() { UserId = 5, UserName = "Eve",   CommitteeId = 15, CommitteeName = "Governance Board", IsActive = true  },
    ];

    // ════════════════════════════════════════════════════════════════════
    // Part 1 — FindOvercommittedMembers
    // ════════════════════════════════════════════════════════════════════

    [Fact]
    public void FindOvercommittedMembers_ReturnsEmpty_WhenInputIsNull()
    {
        var result = _sut.FindOvercommittedMembers(null!, threshold: 2);
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void FindOvercommittedMembers_ReturnsEmpty_WhenInputIsEmpty()
    {
        var result = _sut.FindOvercommittedMembers([], threshold: 2);
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void FindOvercommittedMembers_ExcludesInactiveMemberships()
    {
        // Bob has 1 active + 1 inactive — total active = 1, below threshold of 0
        var data = new List<CommitteeMembership>
        {
            new() { UserId = 1, UserName = "Bob", CommitteeId = 10, CommitteeName = "Committee A", IsActive = true  },
            new() { UserId = 1, UserName = "Bob", CommitteeId = 11, CommitteeName = "Committee B", IsActive = false },
            new() { UserId = 1, UserName = "Bob", CommitteeId = 12, CommitteeName = "Committee C", IsActive = false },
        };
        var result = _sut.FindOvercommittedMembers(data, threshold: 1);
        Assert.Empty(result); // only 1 active membership, not MORE than 1
    }

    [Fact]
    public void FindOvercommittedMembers_ReturnsEmpty_WhenNobodyExceedsThreshold()
    {
        var result = _sut.FindOvercommittedMembers(BuildSampleData(), threshold: 10);
        Assert.Empty(result);
    }

    [Fact]
    public void FindOvercommittedMembers_DoesNotInclude_MemberWithExactlyThresholdCount()
    {
        // David has exactly 2 active committees — threshold is 2 — should NOT appear
        var result = _sut.FindOvercommittedMembers(BuildSampleData(), threshold: 2);
        Assert.DoesNotContain(result, m => m.UserName == "David");
    }

    [Fact]
    public void FindOvercommittedMembers_OrdersByCountDescending_ThenNameAscending()
    {
        var result = _sut.FindOvercommittedMembers(BuildSampleData(), threshold: 2);

        // Carol (4) must come first, then Alice (3), then Eve (3)
        Assert.Equal(3, result.Count);
        Assert.Equal("Carol", result[0].UserName);
        Assert.Equal(4,       result[0].ActiveCommitteeCount);

        // Alice and Eve both have 3 — alphabetical tie-break
        Assert.Equal("Alice", result[1].UserName);
        Assert.Equal("Eve",   result[2].UserName);
    }

    [Fact]
    public void FindOvercommittedMembers_ReturnsCorrectCommitteeNames()
    {
        var result = _sut.FindOvercommittedMembers(BuildSampleData(), threshold: 2);
        var carol  = result.Single(m => m.UserName == "Carol");

        Assert.Equal(4, carol.Committees.Count);
        Assert.Contains("Health & Safety",  carol.Committees);
        Assert.Contains("Finance Review",   carol.Committees);
        Assert.Contains("Risk Management",  carol.Committees);
        Assert.Contains("Governance Board", carol.Committees);
    }

    // ════════════════════════════════════════════════════════════════════
    // Part 2 — FindSharedCommittees
    // ════════════════════════════════════════════════════════════════════

    [Fact]
    public void FindSharedCommittees_ReturnsEmpty_WhenInputIsNull()
    {
        var result = _sut.FindSharedCommittees(null!, 1, 2);
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void FindSharedCommittees_ReturnsEmpty_WhenNoSharedCommittees()
    {
        // David (4) and Eve (5) share no committees
        var result = _sut.FindSharedCommittees(BuildSampleData(), userIdA: 4, userIdB: 5);
        Assert.Empty(result);
    }

    [Fact]
    public void FindSharedCommittees_ReturnsSharedCommittees_Alphabetically()
    {
        // Alice (1) and Carol (3) share Health & Safety and Finance Review
        var result = _sut.FindSharedCommittees(BuildSampleData(), userIdA: 1, userIdB: 3);

        Assert.Equal(2, result.Count);
        Assert.Equal("Finance Review",  result[0]); // F before H
        Assert.Equal("Health & Safety", result[1]);
    }

    [Fact]
    public void FindSharedCommittees_IgnoresInactiveMemberships()
    {
        // Bob's Policy Review membership is inactive — should not count as shared
        var data = new List<CommitteeMembership>
        {
            new() { UserId = 1, UserName = "Alice", CommitteeId = 13, CommitteeName = "Policy Review", IsActive = true  },
            new() { UserId = 2, UserName = "Bob",   CommitteeId = 13, CommitteeName = "Policy Review", IsActive = false },
        };
        var result = _sut.FindSharedCommittees(data, userIdA: 1, userIdB: 2);
        Assert.Empty(result);
    }

    [Fact]
    public void FindSharedCommittees_ReturnsEmpty_WhenEitherUserNotFound()
    {
        var result = _sut.FindSharedCommittees(BuildSampleData(), userIdA: 1, userIdB: 999);
        Assert.Empty(result);
    }

    [Fact]
    public void FindSharedCommittees_NoDuplicates_InResult()
    {
        // Duplicate membership records for same committee — result should have no duplicates
        var data = new List<CommitteeMembership>
        {
            new() { UserId = 1, UserName = "Alice", CommitteeId = 10, CommitteeName = "Health & Safety", IsActive = true },
            new() { UserId = 1, UserName = "Alice", CommitteeId = 10, CommitteeName = "Health & Safety", IsActive = true }, // duplicate
            new() { UserId = 2, UserName = "Bob",   CommitteeId = 10, CommitteeName = "Health & Safety", IsActive = true },
        };
        var result = _sut.FindSharedCommittees(data, userIdA: 1, userIdB: 2);
        Assert.Single(result);
        Assert.Equal("Health & Safety", result[0]);
    }
}
