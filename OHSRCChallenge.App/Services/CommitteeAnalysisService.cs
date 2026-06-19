namespace OHSRCChallenge.App.Services;

using OHSRCChallenge.App.Models;

/// <summary>
/// In-memory analysis service — operates on provided lists, no database required.
/// </summary>
public class CommitteeAnalysisService
{
    /// <summary>
    /// Returns all members who are active in MORE THAN <paramref name="threshold"/> committees.
    ///
    /// Requirements:
    ///   - Only count memberships where IsActive == true
    ///   - Return members with STRICTLY MORE THAN threshold active committees
    ///   - Order by ActiveCommitteeCount descending
    ///   - Tie-break alphabetically by UserName ascending
    ///   - Return an empty list (never null) when input is null or empty
    /// </summary>
    public List<OvercommittedMember> FindOvercommittedMembers(
        List<CommitteeMembership> memberships,
        int threshold)
    {
        // TODO: Implement
        throw new NotImplementedException();
    }

    /// <summary>
    /// Returns the names of all ACTIVE committees that both users belong to, ordered alphabetically.
    ///
    /// Requirements:
    ///   - Only consider active memberships (IsActive == true) for both users
    ///   - No duplicates in the result
    ///   - Order alphabetically
    ///   - Return an empty list (never null) when input is null or empty
    ///
    /// Hint: think about time complexity — how can you avoid an O(n²) nested loop?
    /// </summary>
    public List<string> FindSharedCommittees(
        List<CommitteeMembership> memberships,
        int userIdA,
        int userIdB)
    {
        // TODO: Implement
        throw new NotImplementedException();
    }

    /// <summary>
    /// BONUS — implement if Parts 1 and 2 are done.
    ///
    /// For each committee, return the number of active members.
    /// Order by member count descending.
    /// Only include committees that have at least one active member.
    ///
    /// Expected output for the sample data:
    ///   Health &amp; Safety    → 3
    ///   Finance Review     → 3
    ///   Audit Committee    → 2
    ///   Risk Management    → 2
    ///   Governance Board   → 2
    ///   Policy Review      → 1
    /// </summary>
    public Dictionary<string, int> GetCommitteeMemberCounts(
        List<CommitteeMembership> memberships)
    {
        // TODO: Implement (bonus)
        throw new NotImplementedException();
    }
}
