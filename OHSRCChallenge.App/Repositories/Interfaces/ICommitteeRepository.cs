namespace OHSRCChallenge.App.Repositories.Interfaces;

using OHSRCChallenge.App.Data.Entities;

public interface ICommitteeRepository : IGenericRepository<CommitteeEntity>
{
    /// <summary>
    /// Returns all committees that are NOT deleted, ordered by Name ascending.
    /// </summary>
    Task<List<CommitteeEntity>> GetAllActiveAsync();

    /// <summary>
    /// Returns a single committee by ID only if it is NOT deleted.
    /// Returns null if not found or already deleted.
    /// </summary>
    Task<CommitteeEntity?> GetActiveByIdAsync(int id);

    /// <summary>
    /// Soft-deletes a committee — sets IsDeleted = true and records who deleted it and when.
    /// Returns false if the committee does not exist or is already deleted.
    /// </summary>
    Task<bool> SoftDeleteAsync(int committeeId, int deletedBy);
}
