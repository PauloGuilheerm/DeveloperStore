using AutoMapper;
using DeveloperStore.Application.Carts.Dtos;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Repositories;
using MediatR;

namespace DeveloperStore.Application.Carts.Commands;

public class CreateCartCommandHandler : IRequestHandler<CreateCartCommand, CartDto>
{
    private readonly ICartRepository _repository;
    private readonly IMapper _mapper;

    public CreateCartCommandHandler(ICartRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<CartDto> Handle(CreateCartCommand request, CancellationToken cancellationToken)
    {
        var cart = _mapper.Map<Cart>(request.Cart);

        await _repository.AddAsync(cart, cancellationToken);

        return _mapper.Map<CartDto>(cart);
    }
}


