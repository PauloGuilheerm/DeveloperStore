namespace DeveloperStore.Application.Auth.Commands;

using DeveloperStore.Application.Auth.Dtos;
using DeveloperStore.Domain.Auth;
using MediatR;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponseDto>
{
    private readonly IAuthService _authService;

    public LoginCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<LoginResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _authService.ValidateUserAsync(request.Username, request.Password, cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedAccessException("Invalid credentials");
        }

        var token = _authService.GenerateToken(user);
        return new LoginResponseDto { Token = token };
    }
}


