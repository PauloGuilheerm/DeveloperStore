namespace DeveloperStore.IntegrationTests;

public static class TestHelpers
{
    /// <summary>
    /// Cria um cliente HTTP autenticado para testes usando o TestAuthHandler.
    /// Não precisa gerar token JWT real, apenas envia "Bearer fake-token".
    /// </summary>
    public static HttpClient CreateAuthenticatedClient(CustomWebApplicationFactory factory)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "fake-token");
        return client;
    }
}

