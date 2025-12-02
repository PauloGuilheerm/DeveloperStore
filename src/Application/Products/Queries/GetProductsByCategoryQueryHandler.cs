using AutoMapper;
using DeveloperStore.Application.Products.Dtos;
using DeveloperStore.Domain.Common;
using DeveloperStore.Domain.Repositories;
using MediatR;

namespace DeveloperStore.Application.Products.Queries;

public class GetProductsByCategoryQueryHandler : IRequestHandler<GetProductsByCategoryQuery, PagedResult<ProductDto>>
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public GetProductsByCategoryQueryHandler(IProductRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductDto>> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
    {
        var paged = await _repository.GetByCategoryPagedAsync(
            request.Category,
            request.Page,
            request.Size,
            request.Order,
            request.Filters,
            cancellationToken);

        var data = _mapper.Map<IReadOnlyCollection<ProductDto>>(paged.Data);

        return new PagedResult<ProductDto>(data, paged.TotalItems, paged.CurrentPage, paged.TotalPages);
    }
}


