using Shared.Kernel;

namespace Procurement.Application.Abstractions;

public interface IProcurementStore
{
    IQueryable<T> Query<T>() where T : class;
    Task<T?> FindAsync<T>(Guid id, CancellationToken cancellationToken = default) where T : class;
    Task AddAsync<T>(T entity, CancellationToken cancellationToken = default) where T : class;
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
