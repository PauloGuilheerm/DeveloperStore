using AutoMapper;
using DeveloperStore.Application.Products.Dtos;
using DeveloperStore.Domain.Repositories;
using MediatR;

namespace DeveloperStore.Application.Products.Commands;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ProductDto?>
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public UpdateProductCommandHandler(IProductRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ProductDto?> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (existing is null)
        {
            return null;
        }

        existing.SetTitle(request.Product.Title);
        existing.SetPrice(request.Product.Price);
        existing.SetDescription(request.Product.Description);
        existing.SetCategory(request.Product.Category);
        existing.SetImage(request.Product.Image);

        if (request.Product.Rating is not null)
        {
            var rating = _mapper.Map<Domain.ValueObjects.Rating>(request.Product.Rating);
            existing.SetRating(rating);
        }

        await _repository.UpdateAsync(existing, cancellationToken);

        return _mapper.Map<ProductDto>(existing);
    }
}


