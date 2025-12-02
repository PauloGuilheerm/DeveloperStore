using System.Net;
using System.Net.Http.Json;
using DeveloperStore.Application.Products.Dtos;

namespace DeveloperStore.IntegrationTests;

public class ProductsEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductsEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task deve_criar_atualizar_e_deletar_produto()
    {
        var novo = new ProductDto
        {
            Title = "Produto API",
            Price = 99,
            Description = "via api",
            Category = "cat-api",
            Image = "img",
            Rating = new RatingDto { Rate = 4, Count = 1 }
        };

        // POST
        var postResponse = await _client.PostAsJsonAsync("/products", novo);
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
        var criado = await postResponse.Content.ReadFromJsonAsync<ProductDto>();
        Assert.NotNull(criado);

        var id = criado!.Id;

        // PUT
        var atualizado = new ProductDto
        {
            Id = criado.Id,
            Title = "Produto API Editado",
            Price = criado.Price,
            Description = criado.Description,
            Category = criado.Category,
            Image = criado.Image,
            Rating = criado.Rating
        };
        var putResponse = await _client.PutAsJsonAsync($"/products/{id}", atualizado);
        Assert.Equal(HttpStatusCode.OK, putResponse.StatusCode);

        // GET
        var getResponse = await _client.GetAsync($"/products/{id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var obtido = await getResponse.Content.ReadFromJsonAsync<ProductDto>();
        Assert.Equal("Produto API Editado", obtido!.Title);

        // DELETE
        var deleteResponse = await _client.DeleteAsync($"/products/{id}");
        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);
    }
}


