using DeveloperStore.Api.Common;
using DeveloperStore.Application.Auth.Commands;
using DeveloperStore.Application.Auth.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DeveloperStore.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto request, CancellationToken cancellationToken)
    {
        try
        {
            var command = new LoginCommand(request.Username, request.Password);
            var response = await _mediator.Send(command, cancellationToken);
            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new ErrorResponse(
                "AuthenticationError",
                "Invalid authentication token",
                ex.Message));
        }
    }
}


