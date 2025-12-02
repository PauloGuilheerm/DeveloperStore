using System.Net;
using System.Net.Http.Json;
using DeveloperStore.Application.Sales.Dtos;

namespace DeveloperStore.IntegrationTests;

public class SalesEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public SalesEndpointsTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private HttpClient GetAuthenticatedClient()
    {
        return TestHelpers.CreateAuthenticatedClient(_factory);
    }

    private static SaleDto NovaSaleDto(int customerId, int branchId)
    {
        return new SaleDto
        {
            SaleNumber = $"S-{Guid.NewGuid():N}".Substring(0, 10),
            Date = DateTime.UtcNow,
            CustomerId = customerId,
            CustomerName = "Customer API",
            BranchId = branchId,
            BranchName = "Branch API",
            Items = new List<SaleItemDto>
            {
                new()
                {
                    ProductId = 1,
                    ProductName = "Produto API",
                    UnitPrice = 100,
                    Quantity = 10
                }
            }
        };
    }

    [Fact]
    public async Task deve_criar_atualizar_cancelar_e_deletar_venda()
    {
        var authClient = GetAuthenticatedClient();
        var novo = NovaSaleDto(1, 1);

        // POST
        var postResponse = await authClient.PostAsJsonAsync("/sales", novo);
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
        var criada = await postResponse.Content.ReadFromJsonAsync<SaleDto>();
        Assert.NotNull(criada);
        var id = criada!.Id;

        // PUT
        criada.Items[0].Quantity = 20;
        var putResponse = await authClient.PutAsJsonAsync($"/sales/{id}", criada);
        Assert.Equal(HttpStatusCode.OK, putResponse.StatusCode);

        // PATCH cancel
        var cancelResponse = await authClient.PatchAsync($"/sales/{id}/cancel", null);
        Assert.Equal(HttpStatusCode.OK, cancelResponse.StatusCode);
        var cancelada = await cancelResponse.Content.ReadFromJsonAsync<SaleDto>();
        Assert.True(cancelada!.IsCancelled);

        // GET (não requer autenticação)
        var getResponse = await _client.GetAsync($"/sales/{id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        // DELETE
        var deleteResponse = await authClient.DeleteAsync($"/sales/{id}");
        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task deve_retornar_vendas_paginadas()
    {
        var response = await _client.GetAsync("/sales?_page=1&_size=10");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task nao_deve_permitir_criar_venda_com_quantidade_maior_que_vinte()
    {
        var authClient = GetAuthenticatedClient();
        var dto = NovaSaleDto(1, 1);
        dto.Items[0].Quantity = 21;

        var response = await authClient.PostAsJsonAsync("/sales", dto);
        
        // Deve retornar 400 Bad Request devido à validação do SaleDtoValidator
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task nao_deve_permitir_atualizar_venda_com_quantidade_maior_que_vinte()
    {
        var authClient = GetAuthenticatedClient();
        var novo = NovaSaleDto(1, 1);
        var postResponse = await authClient.PostAsJsonAsync("/sales", novo);
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
        var criada = await postResponse.Content.ReadFromJsonAsync<SaleDto>();
        Assert.NotNull(criada);

        criada!.Items[0].Quantity = 21;
        var putResponse = await authClient.PutAsJsonAsync($"/sales/{criada.Id}", criada);
        
        // Deve retornar 400 Bad Request devido à validação
        Assert.Equal(HttpStatusCode.BadRequest, putResponse.StatusCode);
    }
}



