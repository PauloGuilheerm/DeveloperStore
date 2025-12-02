using System.Net;
using System.Net.Http.Json;
using DeveloperStore.Application.Products.Dtos;

namespace DeveloperStore.IntegrationTests;

public class ProductsIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductsIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task deve_retornar_produtos_paginados()
    {
        var response = await _client.GetAsync("/products?_page=1&_size=10");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<PagedResponse<ProductDto>>();
        Assert.NotNull(payload);
        Assert.True(payload!.TotalItems >= 1);
        Assert.NotEmpty(payload.Data);
    }
}

public class PagedResponse<T>
{
    public IEnumerable<T> Data { get; set; } = Enumerable.Empty<T>();
    public int TotalItems { get; set; }
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
}