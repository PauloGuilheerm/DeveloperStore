namespace DeveloperStore.Application.Users.Dtos;

using DeveloperStore.Domain.Enums;

public class NameDto
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
}

public class GeolocationDto
{
    public string Lat { get; init; } = string.Empty;
    public string Long { get; init; } = string.Empty;
}

public class AddressDto
{
    public string City { get; init; } = string.Empty;
    public string Street { get; init; } = string.Empty;
    public int Number { get; init; }
    public string Zipcode { get; init; } = string.Empty;
    public GeolocationDto Geolocation { get; init; } = new();
}

public class UserDto
{
    public int Id { get; init; }
    public string Email { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public NameDto Name { get; init; } = new();
    public AddressDto Address { get; init; } = new();
    public string Phone { get; init; } = string.Empty;
    public UserStatus Status { get; init; }
    public UserRole Role { get; init; }
}


