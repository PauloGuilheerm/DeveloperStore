namespace DeveloperStore.Infrastructure.Repositories;

using DeveloperStore.Infrastructure.Persistence.Mongo;
using MongoDB.Driver;

public class SalesReadRepository : ISalesReadRepository
{
    private readonly IMongoCollection<SalesReadModel> _collection;

    public SalesReadRepository(MongoSettings settings)
    {
        var client = new MongoClient(settings.ConnectionString);
        var database = client.GetDatabase(settings.Database);
        _collection = database.GetCollection<SalesReadModel>(settings.SalesCollection);
    }

    public async Task UpsertAsync(SalesReadModel model, CancellationToken cancellationToken = default)
    {
        await _collection.ReplaceOneAsync(
            x => x.SaleId == model.SaleId,
            model,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);
    }

    public async Task DeleteAsync(int saleId, CancellationToken cancellationToken = default)
    {
        await _collection.DeleteOneAsync(x => x.SaleId == saleId, cancellationToken);
    }

    public async Task<IReadOnlyCollection<SalesReadModel>> GetByDateRangeAsync(
        DateTime? minDate,
        DateTime? maxDate,
        CancellationToken cancellationToken = default)
    {
        var filterBuilder = Builders<SalesReadModel>.Filter;
        var filter = FilterDefinition<SalesReadModel>.Empty;

        if (minDate.HasValue)
        {
            filter &= filterBuilder.Gte(x => x.Date, minDate.Value);
        }

        if (maxDate.HasValue)
        {
            filter &= filterBuilder.Lte(x => x.Date, maxDate.Value);
        }

        var cursor = await _collection.FindAsync(filter, cancellationToken: cancellationToken);
        return await cursor.ToListAsync(cancellationToken);
    }

    public async Task<SalesReadModel?> GetByIdAsync(int saleId, CancellationToken cancellationToken = default)
    {
        var result = await _collection.FindAsync(x => x.SaleId == saleId, cancellationToken: cancellationToken);
        return await result.FirstOrDefaultAsync(cancellationToken);
    }
}



