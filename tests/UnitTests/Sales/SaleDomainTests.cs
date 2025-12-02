using Bogus;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Enums;

namespace DeveloperStore.UnitTests.Sales;

public class SaleDomainTests
{
    private readonly Faker _faker = new();

    private Sale CreateBasicSale()
    {
        return Sale.Create(
            saleNumber: _faker.Random.AlphaNumeric(10),
            date: DateTime.UtcNow,
            customerId: 1,
            customerName: "Customer Test",
            branchId: 1,
            branchName: "Branch Test");
    }

    [Theory]
    [InlineData(3, 0.0)]
    [InlineData(4, 0.10)]
    [InlineData(9, 0.10)]
    [InlineData(10, 0.20)]
    [InlineData(20, 0.20)]
    public void deve_aplicar_desconto_corretamente_por_quantidade(int quantity, double expectedDiscount)
    {
        var sale = CreateBasicSale();

        var unitPrice = 100m;

        var item = sale.AddItem(1, "Produto", unitPrice, quantity);

        Assert.Equal((decimal)expectedDiscount, item.DiscountPercentage);

        var expectedLineTotal = unitPrice * quantity * (1 - (decimal)expectedDiscount);
        Assert.Equal(expectedLineTotal, item.LineTotal);

        Assert.Equal(expectedLineTotal, sale.TotalAmount);
    }

    [Fact]
    public void nao_deve_permitir_quantidade_maior_que_vinte()
    {
        var sale = CreateBasicSale();

        Assert.Throws<InvalidOperationException>(() =>
            sale.AddItem(1, "Produto", 100m, 21));
    }

    [Fact]
    public void deve_cancelar_venda_e_nao_permitir_modificacoes_posteriores()
    {
        var sale = CreateBasicSale();
        sale.AddItem(1, "Produto", 100m, 4);

        sale.CancelSale();

        Assert.True(sale.IsCancelled);
        Assert.Equal(SaleStatus.Cancelled, sale.Status);

        Assert.Throws<InvalidOperationException>(() =>
            sale.AddItem(2, "Outro Produto", 50m, 4));

        Assert.Throws<InvalidOperationException>(() =>
            sale.UpdateItemQuantity(1, 10));
    }

    [Fact]
    public void deve_disparar_eventos_corretamente()
    {
        var sale = CreateBasicSale();

        // SaleCreated já deve ter sido adicionado
        Assert.Single(sale.DomainEvents);

        sale.AddItem(1, "Produto", 100m, 4);
        sale.AddItem(2, "Produto 2", 50m, 10);

        // SaleModified para cada AddItem
        Assert.True(sale.DomainEvents.OfType<DeveloperStore.Domain.Events.SaleModifiedEvent>().Any());

        sale.RemoveItem(2);

        Assert.True(sale.DomainEvents.OfType<DeveloperStore.Domain.Events.ItemCancelledEvent>().Any());

        sale.CancelSale();

        Assert.True(sale.DomainEvents.OfType<DeveloperStore.Domain.Events.SaleCancelledEvent>().Any());
    }
}



