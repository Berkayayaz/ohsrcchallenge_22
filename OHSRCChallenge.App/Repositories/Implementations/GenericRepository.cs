namespace OHSRCChallenge.App.Repositories.Implementations;

using Microsoft.EntityFrameworkCore;
using OHSRCChallenge.App.Data;
using OHSRCChallenge.App.Repositories.Interfaces;

/// <summary>
/// Base repository providing standard CRUD operations.
///
/// CANDIDATE TODO:
///   Implement all four methods following these rules:
///   - Always use:  await using var context = _contextFactory.CreateDbContext();
///   - GetByIdAsync and GetAllAsync must use .AsNoTracking()
///   - CreateAsync and UpdateAsync must NOT use .AsNoTracking() (tracked context needed for writes)
///   - All methods must be fully async — no .Result or .Wait()
/// </summary>
public class GenericRepository<T>(IDbContextFactory<OhsDbContext> contextFactory)
    : IGenericRepository<T> where T : class
{
    protected readonly IDbContextFactory<OhsDbContext> _contextFactory = contextFactory;

    // TODO: Implement GetByIdAsync(int id)
    //       - Create a context with _contextFactory.CreateDbContext()
    //       - Use AsNoTracking()
    //       - Use FindAsync(id) or FirstOrDefaultAsync
    public virtual async Task<T?> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    // TODO: Implement GetAllAsync()
    //       - Create a context with _contextFactory.CreateDbContext()
    //       - Use AsNoTracking()
    //       - Return ToListAsync()
    public virtual async Task<List<T>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    // TODO: Implement CreateAsync(T entity)
    //       - Create a context (NO AsNoTracking — write operation)
    //       - Use context.Set<T>().AddAsync(entity)
    //       - Call context.SaveChangesAsync()
    //       - Return the entity
    public virtual async Task<T> CreateAsync(T entity)
    {
        throw new NotImplementedException();
    }

    // TODO: Implement UpdateAsync(T entity)
    //       - Create a context (NO AsNoTracking — write operation)
    //       - Use context.Set<T>().Update(entity)
    //       - Call context.SaveChangesAsync()
    //       - Return the entity
    public virtual async Task<T> UpdateAsync(T entity)
    {
        throw new NotImplementedException();
    }
}
