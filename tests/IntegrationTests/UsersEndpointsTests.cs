using System.Net;
using System.Net.Http.Json;
using DeveloperStore.Application.Users.Dtos;

namespace DeveloperStore.IntegrationTests;

public class UsersEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public UsersEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static UserDto NovoUserDto(string username)
    {
        return new UserDto
        {
            Email = $"{username}@test.com",
            Username = username,
            Password = "password123",
            Name = new NameDto { FirstName = "User", LastName = "Test" },
            Address = new AddressDto
            {
                City = "City",
                Street = "Street",
                Number = 1,
                Zipcode = "00000-000",
                Geolocation = new GeolocationDto { Lat = "0", Long = "0" }
            },
            Phone = "9999-9999",
            Status = DeveloperStore.Domain.Enums.UserStatus.Active,
            Role = DeveloperStore.Domain.Enums.UserRole.Customer
        };
    }

    [Fact]
    public async Task deve_criar_atualizar_e_deletar_usuario()
    {
        var novo = NovoUserDto("userapi");

        // POST
        var postResponse = await _client.PostAsJsonAsync("/users", novo);
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
        var criado = await postResponse.Content.ReadFromJsonAsync<UserDto>();
        Assert.NotNull(criado);
        var id = criado!.Id;

        // PUT
        var atualizado = NovoUserDto("userapi-editado");
        var putResponse = await _client.PutAsJsonAsync($"/users/{id}", atualizado);
        Assert.Equal(HttpStatusCode.OK, putResponse.StatusCode);

        // GET
        var getResponse = await _client.GetAsync($"/users/{id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var obtido = await getResponse.Content.ReadFromJsonAsync<UserDto>();
        Assert.Equal("userapi-editado", obtido!.Username);

        // DELETE
        var deleteResponse = await _client.DeleteAsync($"/users/{id}");
        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task deve_retornar_usuarios_paginados_com_filtro()
    {
        // garante pelo menos um usuário para filtro
        await _client.PostAsJsonAsync("/users", NovoUserDto("filtro"));

        var response = await _client.GetAsync("/users?_page=1&_size=10&username=filtro*");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task nao_deve_retornar_usuario_inexistente()
    {
        var response = await _client.GetAsync("/users/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}


