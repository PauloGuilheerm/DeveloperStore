namespace DeveloperStore.Infrastructure.Repositories;

using DeveloperStore.Infrastructure.Persistence.Mongo;

public interface ISalesReadRepository
{
    Task UpsertAsync(SalesReadModel model, CancellationToken cancellationToken = default);
    Task DeleteAsync(int saleId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<SalesReadModel>> GetByDateRangeAsync(
        DateTime? minDate,
        DateTime? maxDate,
        CancellationToken cancellationToken = default);
    Task<SalesReadModel?> GetByIdAsync(int saleId, CancellationToken cancellationToken = default);
}


