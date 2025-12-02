namespace DeveloperStore.Infrastructure.Repositories;

using DeveloperStore.Domain.Common;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Repositories;
using DeveloperStore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public class CartRepository : ICartRepository
{
    private readonly AppDbContext _context;

    public CartRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Cart>> GetPagedAsync(
        int page,
        int size,
        string? orderBy,
        IDictionary<string, string?> filters,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Carts.AsQueryable();

        query = query.ApplyFilters(filters)
            .ApplyOrdering(orderBy);

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling(totalItems / (double)size);

        return new PagedResult<Cart>(items, totalItems, page, totalPages);
    }

    public Task<Cart?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _context.Carts
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task AddAsync(Cart cart, CancellationToken cancellationToken = default)
    {
        await _context.Carts.AddAsync(cart, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Cart cart, CancellationToken cancellationToken = default)
    {
        _context.Carts.Update(cart);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Cart cart, CancellationToken cancellationToken = default)
    {
        _context.Carts.Remove(cart);
        await _context.SaveChangesAsync(cancellationToken);
    }
}


