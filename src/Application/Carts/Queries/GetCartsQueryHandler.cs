using AutoMapper;
using DeveloperStore.Application.Carts.Dtos;
using DeveloperStore.Domain.Common;
using DeveloperStore.Domain.Repositories;
using MediatR;

namespace DeveloperStore.Application.Carts.Queries;

public class GetCartsQueryHandler : IRequestHandler<GetCartsQuery, PagedResult<CartDto>>
{
    private readonly ICartRepository _repository;
    private readonly IMapper _mapper;

    public GetCartsQueryHandler(ICartRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<CartDto>> Handle(GetCartsQuery request, CancellationToken cancellationToken)
    {
        var paged = await _repository.GetPagedAsync(
            request.Page,
            request.Size,
            request.Order,
            request.Filters,
            cancellationToken);

        var data = _mapper.Map<IReadOnlyCollection<CartDto>>(paged.Data);

        return new PagedResult<CartDto>(data, paged.TotalItems, paged.CurrentPage, paged.TotalPages);
    }
}


