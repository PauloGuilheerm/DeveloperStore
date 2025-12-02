using AutoMapper;
using DeveloperStore.Application.Common.Mapping;
using DeveloperStore.Application.Sales.Commands;
using DeveloperStore.Application.Sales.Dtos;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.Events;
using DeveloperStore.Domain.Repositories;
using NSubstitute;

namespace DeveloperStore.UnitTests.Sales;

public class SaleHandlersTests
{
    private readonly ISaleRepository _repo = Substitute.For<ISaleRepository>();
    private readonly IEventPublisher _eventPublisher = Substitute.For<IEventPublisher>();
    private readonly IMapper _mapper;

    public SaleHandlersTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<DomainToDtoProfile>());
        _mapper = config.CreateMapper();
    }

    [Fact]
    public async Task deve_criar_venda_com_descontos_corretos()
    {
        var dto = new SaleDto
        {
            SaleNumber = "S0001",
            Date = DateTime.UtcNow,
            CustomerId = 1,
            CustomerName = "Cliente",
            BranchId = 1,
            BranchName = "Filial",
            Items = new List<SaleItemDto>
            {
                new()
                {
                    ProductId = 1,
                    ProductName = "Produto",
                    UnitPrice = 100,
                    Quantity = 10
                }
            }
        };

        var handler = new CreateSaleCommandHandler(_repo, _mapper, _eventPublisher);

        Sale? saved = null;
        await _repo.AddAsync(Arg.Do<Sale>(s => saved = s), Arg.Any<CancellationToken>());

        var result = await handler.Handle(new CreateSaleCommand(dto), CancellationToken.None);

        Assert.NotNull(saved);
        Assert.Single(saved!.Items);
        Assert.Equal(0.20m, saved.Items.First().DiscountPercentage);

        Assert.Equal(saved.TotalAmount, result.TotalAmount);

        await _eventPublisher.Received().PublishAsync(Arg.Any<IEnumerable<IDomainEvent>>());
    }

    [Fact]
    public async Task deve_atualizar_venda_e_recalcular_total()
    {
        var sale = Sale.Create("S0002", DateTime.UtcNow, 1, "Cliente", 1, "Filial");
        sale.AddItem(1, "Produto", 100, 4);
        typeof(Sale).GetProperty("Id")!.SetValue(sale, 1);

        _repo.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(sale);

        var dto = new SaleDto
        {
            SaleNumber = "S0002",
            Date = sale.Date,
            CustomerId = sale.CustomerId,
            CustomerName = sale.CustomerName,
            BranchId = sale.BranchId,
            BranchName = sale.BranchName,
            Items = new List<SaleItemDto>
            {
                new()
                {
                    ProductId = 1,
                    ProductName = "Produto",
                    UnitPrice = 100,
                    Quantity = 10
                }
            }
        };

        var handler = new UpdateSaleCommandHandler(_repo, _mapper, _eventPublisher);

        var result = await handler.Handle(new UpdateSaleCommand(1, dto), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(0.20m, sale.Items.First().DiscountPercentage);
    }

    [Fact]
    public async Task deve_cancelar_venda()
    {
        var sale = Sale.Create("S0003", DateTime.UtcNow, 1, "Cliente", 1, "Filial");
        sale.AddItem(1, "Produto", 100, 4);
        typeof(Sale).GetProperty("Id")!.SetValue(sale, 1);

        _repo.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(sale);

        var handler = new CancelSaleCommandHandler(_repo, _mapper, _eventPublisher);

        var result = await handler.Handle(new CancelSaleCommand(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(sale.IsCancelled);
        Assert.Equal(SaleStatus.Cancelled, sale.Status);
    }

    [Fact]
    public async Task deve_publicar_evento_ao_deletar_venda()
    {
        var sale = Sale.Create("S0004", DateTime.UtcNow, 1, "Cliente", 1, "Filial");
        typeof(Sale).GetProperty("Id")!.SetValue(sale, 1);

        _repo.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(sale);

        var handler = new DeleteSaleCommandHandler(_repo, _eventPublisher);

        var result = await handler.Handle(new DeleteSaleCommand(1), CancellationToken.None);

        Assert.True(result);
        await _repo.Received().DeleteAsync(sale, Arg.Any<CancellationToken>());
        await _eventPublisher.Received().PublishAsync(Arg.Any<IEnumerable<IDomainEvent>>());
    }
}



