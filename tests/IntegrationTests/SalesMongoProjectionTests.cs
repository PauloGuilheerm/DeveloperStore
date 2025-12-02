using System.Net;
using System.Net.Http.Json;
using DeveloperStore.Application.Sales.Dtos;
using DeveloperStore.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DeveloperStore.IntegrationTests;

public class SalesMongoProjectionTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public SalesMongoProjectionTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private HttpClient GetAuthenticatedClient()
    {
        return TestHelpers.CreateAuthenticatedClient(_factory);
    }

    private ISalesReadRepository GetReadRepository()
    {
        using var scope = _factory.Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<ISalesReadRepository>();
    }

    private static SaleDto CreateSaleDto()
    {
        return new SaleDto
        {
            SaleNumber = $"S-{Guid.NewGuid():N}".Substring(0, 10),
            Date = DateTime.UtcNow,
            CustomerId = 1,
            CustomerName = "Customer Projection Test",
            BranchId = 1,
            BranchName = "Branch Projection Test",
            Items = new List<SaleItemDto>
            {
                new()
                {
                    ProductId = 1,
                    ProductName = "Product Projection",
                    UnitPrice = 100,
                    Quantity = 10
                }
            }
        };
    }

    [Fact]
    public async Task deve_projetar_venda_para_read_model_apos_criacao()
    {
        var authClient = GetAuthenticatedClient();
        var dto = CreateSaleDto();
        var postResponse = await authClient.PostAsJsonAsync("/sales", dto);
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        var created = await postResponse.Content.ReadFromJsonAsync<SaleDto>();
        Assert.NotNull(created);

        // Com eventos síncronos, a projeção já deve estar disponível imediatamente
        var readRepo = GetReadRepository();
        var readModel = await readRepo.GetByIdAsync(created!.Id);

        Assert.NotNull(readModel);
        Assert.Equal(created.Id, readModel!.SaleId);
        Assert.Equal(created.SaleNumber, readModel.SaleNumber);
        Assert.Equal(created.CustomerName, readModel.CustomerName);
        Assert.Equal(created.BranchName, readModel.BranchName);
        Assert.Equal(created.TotalAmount, readModel.TotalAmount);
        Assert.False(readModel.IsCancelled);
        Assert.Single(readModel.Items);
        Assert.Equal(10, readModel.Items[0].Quantity);
        Assert.Equal(0.20m, readModel.Items[0].DiscountPercentage);
    }

    [Fact]
    public async Task deve_atualizar_read_model_apos_modificacao()
    {
        var authClient = GetAuthenticatedClient();
        var dto = CreateSaleDto();
        var postResponse = await authClient.PostAsJsonAsync("/sales", dto);
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
        var created = await postResponse.Content.ReadFromJsonAsync<SaleDto>();
        Assert.NotNull(created);

        // Modificar quantidade
        created!.Items[0].Quantity = 20;
        var putResponse = await authClient.PutAsJsonAsync($"/sales/{created.Id}", created);
        Assert.Equal(HttpStatusCode.OK, putResponse.StatusCode);

        // Com eventos síncronos, a projeção já deve estar atualizada imediatamente
        var readRepo = GetReadRepository();
        var readModel = await readRepo.GetByIdAsync(created.Id);

        Assert.NotNull(readModel);
        Assert.Equal(20, readModel!.Items[0].Quantity);
        Assert.Equal(0.20m, readModel.Items[0].DiscountPercentage);
    }

    [Fact]
    public async Task deve_marcar_como_cancelada_no_read_model()
    {
        var authClient = GetAuthenticatedClient();
        var dto = CreateSaleDto();
        var postResponse = await authClient.PostAsJsonAsync("/sales", dto);
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
        var created = await postResponse.Content.ReadFromJsonAsync<SaleDto>();
        Assert.NotNull(created);

        var cancelResponse = await authClient.PatchAsync($"/sales/{created!.Id}/cancel", null);
        Assert.Equal(HttpStatusCode.OK, cancelResponse.StatusCode);

        // Com eventos síncronos, a projeção já deve estar atualizada imediatamente
        var readRepo = GetReadRepository();
        var readModel = await readRepo.GetByIdAsync(created.Id);

        Assert.NotNull(readModel);
        Assert.True(readModel!.IsCancelled);
    }

    [Fact]
    public async Task deve_remover_read_model_apos_delecao()
    {
        var authClient = GetAuthenticatedClient();
        var dto = CreateSaleDto();
        var postResponse = await authClient.PostAsJsonAsync("/sales", dto);
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
        var created = await postResponse.Content.ReadFromJsonAsync<SaleDto>();
        Assert.NotNull(created);

        // Com eventos síncronos, a projeção já deve estar disponível imediatamente
        var readRepo = GetReadRepository();
        var beforeDelete = await readRepo.GetByIdAsync(created!.Id);
        Assert.NotNull(beforeDelete);

        var deleteResponse = await authClient.DeleteAsync($"/sales/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);

        // Com eventos síncronos, a deleção já deve ter sido processada imediatamente
        var afterDelete = await readRepo.GetByIdAsync(created.Id);
        Assert.Null(afterDelete);
    }
}


