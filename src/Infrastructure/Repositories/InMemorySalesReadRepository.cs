namespace DeveloperStore.Infrastructure.Repositories;

using System.Linq;
using DeveloperStore.Infrastructure.Persistence.Mongo;

public class InMemorySalesReadRepository : ISalesReadRepository
{
    private readonly Dictionary<int, SalesReadModel> _data = new();

    public Task UpsertAsync(SalesReadModel model, CancellationToken cancellationToken = default)
    {
        _data[model.SaleId] = model;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int saleId, CancellationToken cancellationToken = default)
    {
        _data.Remove(saleId);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyCollection<SalesReadModel>> GetByDateRangeAsync(
        DateTime? minDate,
        DateTime? maxDate,
        CancellationToken cancellationToken = default)
    {
        var query = _data.Values.AsQueryable();

        if (minDate.HasValue)
        {
            query = query.Where(x => x.Date >= minDate.Value);
        }

        if (maxDate.HasValue)
        {
            query = query.Where(x => x.Date <= maxDate.Value);
        }

        return Task.FromResult<IReadOnlyCollection<SalesReadModel>>(query.ToList());
    }

    public Task<SalesReadModel?> GetByIdAsync(int saleId, CancellationToken cancellationToken = default)
    {
        _data.TryGetValue(saleId, out var model);
        return Task.FromResult<SalesReadModel?>(model);
    }
}

