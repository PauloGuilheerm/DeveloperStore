namespace DeveloperStore.Infrastructure.Repositories;

using DeveloperStore.Domain.Common;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Repositories;
using DeveloperStore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Product>> GetPagedAsync(
        int page,
        int size,
        string? orderBy,
        IDictionary<string, string?> filters,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Products.AsQueryable();

        query = query.ApplyFilters(filters)
            .ApplyOrdering(orderBy);

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling(totalItems / (double)size);

        return new PagedResult<Product>(items, totalItems, page, totalPages);
    }

    public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<string>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _context.Products
            .Select(p => p.Category)
            .Distinct()
            .ToListAsync(cancellationToken);

        return categories;
    }

    public Task<PagedResult<Product>> GetByCategoryPagedAsync(
        string category,
        int page,
        int size,
        string? orderBy,
        IDictionary<string, string?> filters,
        CancellationToken cancellationToken = default)
    {
        var extendedFilters = new Dictionary<string, string?>(filters)
        {
            ["category"] = category
        };

        return GetPagedAsync(page, size, orderBy, extendedFilters, cancellationToken);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await _context.Products.AddAsync(product, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Product product, CancellationToken cancellationToken = default)
    {
        _context.Products.Remove(product);
        await _context.SaveChangesAsync(cancellationToken);
    }
}


