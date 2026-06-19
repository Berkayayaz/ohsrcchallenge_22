namespace OHSRCChallenge.App.Repositories.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICommitteeRepository Committees { get; }
    Task<int> SaveChangesAsync();
}
