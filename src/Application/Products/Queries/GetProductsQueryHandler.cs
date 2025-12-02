namespace DeveloperStore.Application.Products.Queries;

using AutoMapper;
using DeveloperStore.Application.Products.Dtos;
using DeveloperStore.Domain.Common;
using DeveloperStore.Domain.Repositories;
using MediatR;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PagedResult<ProductDto>>
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public GetProductsQueryHandler(IProductRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var paged = await _repository.GetPagedAsync(
            request.Page,
            request.Size,
            request.Order,
            request.Filters,
            cancellationToken);

        var data = _mapper.Map<IReadOnlyCollection<ProductDto>>(paged.Data);

        return new PagedResult<ProductDto>(data, paged.TotalItems, paged.CurrentPage, paged.TotalPages);
    }
}


