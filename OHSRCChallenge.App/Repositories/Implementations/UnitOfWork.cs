namespace OHSRCChallenge.App.Repositories.Implementations;

using Microsoft.EntityFrameworkCore;
using OHSRCChallenge.App.Data;
using OHSRCChallenge.App.Repositories.Interfaces;

/// <summary>
/// Unit of Work — provides access to all repositories through a single entry point.
///
/// CANDIDATE TODO:
///   1. Expose ICommitteeRepository as a property.
///      - Initialise it ONCE in the constructor — do not create a new instance on every access.
///
///   2. Implement SaveChangesAsync.
///      - For this exercise it can return Task.FromResult(0) — repositories manage
///        their own contexts so a shared SaveChanges is not required here.
///
///   3. Implement Dispose (IDisposable).
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly IDbContextFactory<OhsDbContext> _contextFactory;

    // TODO: Replace this stub with a real CommitteeRepository initialisation in the constructor
    public ICommitteeRepository Committees { get; private set; } = null!;

    public UnitOfWork(IDbContextFactory<OhsDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
        // TODO: Initialise Committees here — e.g. Committees = new CommitteeRepository(_contextFactory);
    }

    // TODO: Implement SaveChangesAsync
    public Task<int> SaveChangesAsync()
    {
        throw new NotImplementedException();
    }

    // TODO: Implement Dispose
    public void Dispose()
    {
        // Dispose any managed resources if needed
        GC.SuppressFinalize(this);
    }
}
