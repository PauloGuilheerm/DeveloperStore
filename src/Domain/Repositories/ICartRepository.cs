namespace DeveloperStore.Domain.Repositories;

using DeveloperStore.Domain.Common;
using DeveloperStore.Domain.Entities;

public interface ICartRepository
{
    Task<PagedResult<Cart>> GetPagedAsync(
        int page,
        int size,
        string? orderBy,
        IDictionary<string, string?> filters,
        CancellationToken cancellationToken = default);

    Task<Cart?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(Cart cart, CancellationToken cancellationToken = default);

    Task UpdateAsync(Cart cart, CancellationToken cancellationToken = default);

    Task DeleteAsync(Cart cart, CancellationToken cancellationToken = default);
}


