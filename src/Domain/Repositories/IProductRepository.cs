namespace DeveloperStore.Domain.Repositories;

using DeveloperStore.Domain.Common;
using DeveloperStore.Domain.Entities;

public interface IProductRepository
{
    Task<PagedResult<Product>> GetPagedAsync(
        int page,
        int size,
        string? orderBy,
        IDictionary<string, string?> filters,
        CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<string>> GetCategoriesAsync(CancellationToken cancellationToken = default);

    Task<PagedResult<Product>> GetByCategoryPagedAsync(
        string category,
        int page,
        int size,
        string? orderBy,
        IDictionary<string, string?> filters,
        CancellationToken cancellationToken = default);

    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);

    Task DeleteAsync(Product product, CancellationToken cancellationToken = default);
}


