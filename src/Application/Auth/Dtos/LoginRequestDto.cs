namespace DeveloperStore.Application.Auth.Dtos;

public class LoginRequestDto
{
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}

public class LoginResponseDto
{
    public string Token { get; init; } = string.Empty;
}


