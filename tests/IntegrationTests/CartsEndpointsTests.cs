using System.Net;
using System.Net.Http.Json;
using DeveloperStore.Application.Carts.Dtos;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.ValueObjects;
using DeveloperStore.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace DeveloperStore.IntegrationTests;

public class CartsEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public CartsEndpointsTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<int> SeedUserAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var user = new User(
            "cartuser@test.com",
            "cartuser",
            "password123",
            new Name("Cart", "User"),
            new Address("City", "Street", 1, "00000-000", new Geolocation("0", "0")),
            "9999-9999",
            UserStatus.Active,
            UserRole.Customer);

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return user.Id;
    }

    [Fact]
    public async Task deve_criar_atualizar_e_deletar_carrinho()
    {
        var userId = await SeedUserAsync();

        var novo = new CartDto
        {
            UserId = userId,
            Date = DateTime.UtcNow,
            Products = new List<CartItemDto>
            {
                new() { ProductId = 1, Quantity = 2 }
            }
        };

        // POST
        var postResponse = await _client.PostAsJsonAsync("/carts", novo);
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
        var criado = await postResponse.Content.ReadFromJsonAsync<CartDto>();
        Assert.NotNull(criado);
        var id = criado!.Id;

        // PUT
        var atualizado = new CartDto
        {
            Id = id,
            UserId = userId,
            Date = DateTime.UtcNow,
            Products = new List<CartItemDto>
            {
                new() { ProductId = 1, Quantity = 3 }
            }
        };

        var putResponse = await _client.PutAsJsonAsync($"/carts/{id}", atualizado);
        Assert.Equal(HttpStatusCode.OK, putResponse.StatusCode);

        // GET
        var getResponse = await _client.GetAsync($"/carts/{id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var obtido = await getResponse.Content.ReadFromJsonAsync<CartDto>();
        Assert.Equal(3, obtido!.Products.First().Quantity);

        // DELETE
        var deleteResponse = await _client.DeleteAsync($"/carts/{id}");
        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task deve_retornar_carrinhos_paginados()
    {
        var response = await _client.GetAsync("/carts?_page=1&_size=10");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task nao_deve_retornar_carrinho_inexistente()
    {
        var response = await _client.GetAsync("/carts/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}


