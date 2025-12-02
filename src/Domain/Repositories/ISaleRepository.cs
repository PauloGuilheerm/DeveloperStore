namespace DeveloperStore.Domain.Repositories;

using DeveloperStore.Domain.Common;
using DeveloperStore.Domain.Entities;

public interface ISaleRepository
{
    Task<PagedResult<Sale>> GetPagedAsync(
        int page,
        int size,
        string? orderBy,
        IDictionary<string, string?> filters,
        CancellationToken cancellationToken = default);

    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(Sale sale, CancellationToken cancellationToken = default);

    Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default);

    Task DeleteAsync(Sale sale, CancellationToken cancellationToken = default);
}



