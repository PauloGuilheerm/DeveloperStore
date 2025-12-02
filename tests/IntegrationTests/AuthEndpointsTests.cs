using System.Net;
using System.Net.Http.Json;
using DeveloperStore.Application.Auth.Dtos;
using DeveloperStore.Domain.Entities;
using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.ValueObjects;
using DeveloperStore.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace DeveloperStore.IntegrationTests;

public class AuthEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public AuthEndpointsTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<int> SeedUserAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var user = new User(
            "user@test.com",
            "user",
            "password123",
            new Name("User", "Test"),
            new Address("City", "Street", 1, "00000-000", new Geolocation("0", "0")),
            "9999-9999",
            UserStatus.Active,
            UserRole.Customer);

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return user.Id;
    }

    [Fact]
    public async Task deve_fazer_login_com_sucesso()
    {
        await SeedUserAsync();

        var request = new LoginRequestDto
        {
            Username = "user",
            Password = "password123"
        };

        var response = await _client.PostAsJsonAsync("/auth/login", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        Assert.NotNull(payload);
        Assert.False(string.IsNullOrWhiteSpace(payload!.Token));
    }

    [Fact]
    public async Task nao_deve_fazer_login_com_credenciais_invalidas()
    {
        var request = new LoginRequestDto
        {
            Username = "user",
            Password = "wrong"
        };

        var response = await _client.PostAsJsonAsync("/auth/login", request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}


