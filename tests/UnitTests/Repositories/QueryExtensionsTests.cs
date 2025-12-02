using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.ValueObjects;
using DeveloperStore.Infrastructure.Persistence;
using DeveloperStore.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DeveloperStore.UnitTests.Repositories;

public class QueryExtensionsTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);

        context.Products.AddRange(
            new Product("Camisa Azul", 50, "Desc 1", "clothes", "img", Rating.Empty()),
            new Product("Camisa Vermelha", 150, "Desc 2", "clothes", "img", new Rating(4, 10)),
            new Product("Calça Jeans", 200, "Desc 3", "clothes", "img", new Rating(5, 20)));

        context.SaveChanges();

        return context;
    }

    [Fact]
    public async Task deve_filtrar_por_prefixo_em_title()
    {
        using var context = CreateContext();
        var repo = new ProductRepository(context);

        var filters = new Dictionary<string, string?>
        {
            ["title"] = "Camisa*"
        };

        var result = await repo.GetPagedAsync(1, 10, null, filters);

        Assert.Equal(2, result.TotalItems);
    }

    [Fact]
    public async Task deve_filtrar_por_intervalo_de_preco()
    {
        using var context = CreateContext();
        var repo = new ProductRepository(context);

        var filters = new Dictionary<string, string?>
        {
            ["_minPrice"] = "100",
            ["_maxPrice"] = "200"
        };

        var result = await repo.GetPagedAsync(1, 10, null, filters);

        Assert.Equal(2, result.TotalItems);
    }

    [Fact]
    public async Task deve_ordenar_por_preco_desc_e_title_asc()
    {
        using var context = CreateContext();
        var repo = new ProductRepository(context);

        var result = await repo.GetPagedAsync(
            1,
            10,
            "price desc, title asc",
            new Dictionary<string, string?>());

        Assert.Equal("Calça Jeans", result.Data.First().Title);
    }

    [Fact]
    public async Task deve_paginar_resultados_corretamente()
    {
        using var context = CreateContext();
        var repo = new ProductRepository(context);

        var result = await repo.GetPagedAsync(2, 2, "id asc", new Dictionary<string, string?>());

        Assert.Equal(2, result.CurrentPage);
        Assert.Equal(2, result.TotalPages);
    }
}


