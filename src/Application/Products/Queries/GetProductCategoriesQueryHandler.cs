using DeveloperStore.Domain.Repositories;
using MediatR;

namespace DeveloperStore.Application.Products.Queries;

public class GetProductCategoriesQueryHandler : IRequestHandler<GetProductCategoriesQuery, IReadOnlyCollection<string>>
{
    private readonly IProductRepository _repository;

    public GetProductCategoriesQueryHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyCollection<string>> Handle(GetProductCategoriesQuery request, CancellationToken cancellationToken)
    {
        return _repository.GetCategoriesAsync(cancellationToken);
    }
}


