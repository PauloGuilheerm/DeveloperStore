using DeveloperStore.Api.Common;
using DeveloperStore.Application.Users.Commands;
using DeveloperStore.Application.Users.Dtos;
using DeveloperStore.Application.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeveloperStore.Api.Controllers;

[ApiController]
[Route("users")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<UserDto>>> GetUsers(
        [FromQuery(Name = "_page")] int? page,
        [FromQuery(Name = "_size")] int? size,
        [FromQuery(Name = "_order")] string? order,
        CancellationToken cancellationToken)
    {
        var queryParams = HttpContext.Request.Query
            .Where(kvp => !string.Equals(kvp.Key, "_page", StringComparison.OrdinalIgnoreCase)
                          && !string.Equals(kvp.Key, "_size", StringComparison.OrdinalIgnoreCase)
                          && !string.Equals(kvp.Key, "_order", StringComparison.OrdinalIgnoreCase))
            .ToDictionary(kvp => kvp.Key, kvp => (string?)kvp.Value.ToString());

        var request = new GetUsersQuery(
            page ?? 1,
            size ?? 10,
            order,
            queryParams);

        var result = await _mediator.Send(request, cancellationToken);

        return this.Paginated(result, dto => dto);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetUserByIdQuery(id), cancellationToken);

        if (result is null)
        {
            return NotFound(new ErrorResponse(
                "ResourceNotFound",
                "User not found",
                $"The user with ID {id} does not exist"));
        }

        return result;
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<UserDto>> Create(UserDto dto, CancellationToken cancellationToken)
    {
        var created = await _mediator.Send(new CreateUserCommand(dto), cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<ActionResult<UserDto>> Update(int id, UserDto dto, CancellationToken cancellationToken)
    {
        var updated = await _mediator.Send(new UpdateUserCommand(id, dto), cancellationToken);

        if (updated is null)
        {
            return NotFound(new ErrorResponse(
                "ResourceNotFound",
                "User not found",
                $"The user with ID {id} does not exist"));
        }

        return updated;
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<ActionResult<UserDto>> Delete(int id, CancellationToken cancellationToken)
    {
        var existing = await _mediator.Send(new GetUserByIdQuery(id), cancellationToken);

        if (existing is null)
        {
            return NotFound(new ErrorResponse(
                "ResourceNotFound",
                "User not found",
                $"The user with ID {id} does not exist"));
        }

        var deleted = await _mediator.Send(new DeleteUserCommand(id), cancellationToken);

        if (!deleted)
        {
            return NotFound(new ErrorResponse(
                "ResourceNotFound",
                "User not found",
                $"The user with ID {id} does not exist"));
        }

        return existing;
    }
}


