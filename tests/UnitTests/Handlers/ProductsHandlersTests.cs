using AutoMapper;
using DeveloperStore.Application.Common.Mapping;
using DeveloperStore.Application.Products.Commands;
using DeveloperStore.Application.Products.Dtos;
using DeveloperStore.Application.Products.Queries;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.ValueObjects;
using DeveloperStore.Domain.Repositories;
using NSubstitute;

namespace DeveloperStore.UnitTests.Handlers;

public class ProductsHandlersTests
{
    private readonly IProductRepository _repo = Substitute.For<IProductRepository>();
    private readonly IMapper _mapper;

    public ProductsHandlersTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<DomainToDtoProfile>());
        _mapper = config.CreateMapper();
    }

    [Fact]
    public async Task deve_retornar_produto_por_id()
    {
        var product = new Product("Teste", 10, "d", "c", "i", Rating.Empty());
        typeof(Product).GetProperty("Id")!.SetValue(product, 1);

        _repo.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(product);

        var handler = new GetProductByIdQueryHandler(_repo, _mapper);

        var result = await handler.Handle(new GetProductByIdQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(1, result!.Id);
    }

    [Fact]
    public async Task nao_deve_retornar_produto_que_nao_existe()
    {
        _repo.GetByIdAsync(Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns((Product?)null);

        var handler = new GetProductByIdQueryHandler(_repo, _mapper);

        var result = await handler.Handle(new GetProductByIdQuery(999), CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task deve_criar_produto()
    {
        var dto = new ProductDto
        {
            Title = "Novo",
            Price = 10,
            Description = "d",
            Category = "c",
            Image = "i",
            Rating = new RatingDto { Rate = 5, Count = 1 }
        };

        Product? saved = null;
        await _repo.AddAsync(Arg.Do<Product>(p => saved = p), Arg.Any<CancellationToken>());

        var handler = new CreateProductCommandHandler(_repo, _mapper);

        var result = await handler.Handle(new CreateProductCommand(dto), CancellationToken.None);

        Assert.NotNull(saved);
        Assert.Equal(dto.Title, saved!.Title);
        Assert.Equal(dto.Title, result.Title);
    }
}


