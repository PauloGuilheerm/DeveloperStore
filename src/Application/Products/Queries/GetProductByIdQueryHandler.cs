namespace DeveloperStore.Application.Products.Queries;

using AutoMapper;
using DeveloperStore.Application.Products.Dtos;
using DeveloperStore.Domain.Repositories;
using MediatR;

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public GetProductByIdQueryHandler(IProductRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);
        return product is null ? null : _mapper.Map<ProductDto>(product);
    }
}


