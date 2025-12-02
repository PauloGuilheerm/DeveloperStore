namespace DeveloperStore.Application.Sales.Queries;

using AutoMapper;
using DeveloperStore.Application.Sales.Dtos;
using DeveloperStore.Domain.Repositories;
using MediatR;

public class GetSaleByIdQueryHandler : IRequestHandler<GetSaleByIdQuery, SaleDto?>
{
    private readonly ISaleRepository _repository;
    private readonly IMapper _mapper;

    public GetSaleByIdQueryHandler(ISaleRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<SaleDto?> Handle(GetSaleByIdQuery request, CancellationToken cancellationToken)
    {
        var sale = await _repository.GetByIdAsync(request.Id, cancellationToken);

        return sale is null ? null : _mapper.Map<SaleDto>(sale);
    }
}



