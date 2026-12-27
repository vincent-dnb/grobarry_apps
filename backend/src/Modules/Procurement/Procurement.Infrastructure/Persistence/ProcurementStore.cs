using Microsoft.EntityFrameworkCore;
using Procurement.Application.Abstractions;

namespace Procurement.Infrastructure.Persistence;

public sealed class ProcurementStore : IProcurementStore
{
    private readonly ProcurementDbContext _dbContext;

    public ProcurementStore(ProcurementDbContext dbContext) => _dbContext = dbContext;

    public IQueryable<T> Query<T>() where T : class => _dbContext.Set<T>();

    public async Task<T?> FindAsync<T>(Guid id, CancellationToken cancellationToken = default) where T : class
        => await _dbContext.Set<T>().FindAsync([id], cancellationToken);

    public async Task AddAsync<T>(T entity, CancellationToken cancellationToken = default) where T : class
    {
        await _dbContext.Set<T>().AddAsync(entity, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _dbContext.SaveChangesAsync(cancellationToken);
}
