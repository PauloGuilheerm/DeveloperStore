namespace DeveloperStore.Application.Auth.Commands;

using DeveloperStore.Application.Auth.Dtos;
using MediatR;

public record LoginCommand(string Username, string Password) : IRequest<LoginResponseDto>;


