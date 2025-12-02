using AutoMapper;
using DeveloperStore.Application.Carts.Dtos;
using DeveloperStore.Domain.Repositories;
using MediatR;

namespace DeveloperStore.Application.Carts.Queries;

public class GetCartByIdQueryHandler : IRequestHandler<GetCartByIdQuery, CartDto?>
{
    private readonly ICartRepository _repository;
    private readonly IMapper _mapper;

    public GetCartByIdQueryHandler(ICartRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<CartDto?> Handle(GetCartByIdQuery request, CancellationToken cancellationToken)
    {
        var cart = await _repository.GetByIdAsync(request.Id, cancellationToken);
        return cart is null ? null : _mapper.Map<CartDto>(cart);
    }
}


