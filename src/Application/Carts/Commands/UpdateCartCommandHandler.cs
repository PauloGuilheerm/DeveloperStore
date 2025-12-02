using AutoMapper;
using DeveloperStore.Application.Carts.Dtos;
using DeveloperStore.Domain.Repositories;
using MediatR;

namespace DeveloperStore.Application.Carts.Commands;

public class UpdateCartCommandHandler : IRequestHandler<UpdateCartCommand, CartDto?>
{
    private readonly ICartRepository _repository;
    private readonly IMapper _mapper;

    public UpdateCartCommandHandler(ICartRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<CartDto?> Handle(UpdateCartCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (existing is null)
        {
            return null;
        }

        existing.SetUser(request.Cart.UserId);
        existing.SetDate(request.Cart.Date);
        existing.SetProducts(request.Cart.Products
            .Select(p => new Domain.Entities.CartItem(p.ProductId, p.Quantity)));

        await _repository.UpdateAsync(existing, cancellationToken);

        return _mapper.Map<CartDto>(existing);
    }
}


