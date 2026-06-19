namespace OHSRCChallenge.App.Repositories.Implementations;

using Microsoft.EntityFrameworkCore;
using OHSRCChallenge.App.Data;
using OHSRCChallenge.App.Data.Entities;
using OHSRCChallenge.App.Repositories.Interfaces;

/// <summary>
/// Committee-specific repository.
///
/// CANDIDATE TODO:
///   Implement the three methods below following these rules:
///
///   GetAllActiveAsync:
///     - Only return records where IsDeleted == false
///     - Use AsNoTracking()
///     - Order results by Name ascending
///
///   GetActiveByIdAsync:
///     - Return null if not found OR if IsDeleted == true
///     - Use AsNoTracking()
///
///   SoftDeleteAsync:
///     - Find the committee — return false if not found or already deleted
///     - Do NOT use context.Remove() — this is a soft delete
///     - Set IsDeleted        = true
///     - Set DeleteBy         = deletedBy
///     - Set DeleteTimestamp  = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
///     - Set LastUpdateBy     = deletedBy
///     - Set LastUpdateTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
///     - Persist with SaveChangesAsync and return true
///     - Do NOT use AsNoTracking() here — think about why
/// </summary>
public class CommitteeRepository(IDbContextFactory<OhsDbContext> contextFactory)
    : GenericRepository<CommitteeEntity>(contextFactory), ICommitteeRepository
{
    // TODO: Implement GetAllActiveAsync
    public async Task<List<CommitteeEntity>> GetAllActiveAsync()
    {
        throw new NotImplementedException();
    }

    // TODO: Implement GetActiveByIdAsync
    public async Task<CommitteeEntity?> GetActiveByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    // TODO: Implement SoftDeleteAsync
    // Hint: why can't you use AsNoTracking() here?
    public async Task<bool> SoftDeleteAsync(int committeeId, int deletedBy)
    {
        throw new NotImplementedException();
    }
}
