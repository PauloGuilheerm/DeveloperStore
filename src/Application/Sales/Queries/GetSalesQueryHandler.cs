namespace DeveloperStore.Application.Sales.Queries;

using AutoMapper;
using DeveloperStore.Application.Sales.Dtos;
using DeveloperStore.Domain.Common;
using DeveloperStore.Domain.Repositories;
using MediatR;

public class GetSalesQueryHandler : IRequestHandler<GetSalesQuery, PagedResult<SaleDto>>
{
    private readonly ISaleRepository _repository;
    private readonly IMapper _mapper;

    public GetSalesQueryHandler(ISaleRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<SaleDto>> Handle(GetSalesQuery request, CancellationToken cancellationToken)
    {
        var result = await _repository.GetPagedAsync(
            request.Page,
            request.Size,
            request.OrderBy,
            request.Filters,
            cancellationToken);

        var data = result.Data.Select(s => _mapper.Map<SaleDto>(s)).ToList();

        return new PagedResult<SaleDto>(data, result.TotalItems, result.CurrentPage, result.TotalPages);
    }
}



