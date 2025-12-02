using AutoMapper;
using DeveloperStore.Application.Users.Dtos;
using DeveloperStore.Domain.Repositories;
using MediatR;

namespace DeveloperStore.Application.Users.Commands;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto?>
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;

    public UpdateUserCommandHandler(IUserRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<UserDto?> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (existing is null)
        {
            return null;
        }

        existing.SetEmail(request.User.Email);
        existing.SetUsername(request.User.Username);
        existing.SetPassword(request.User.Password);

        var name = _mapper.Map<Domain.ValueObjects.Name>(request.User.Name);
        var address = _mapper.Map<Domain.ValueObjects.Address>(request.User.Address);

        existing.SetName(name);
        existing.SetAddress(address);
        existing.SetPhone(request.User.Phone);
        existing.SetStatus(request.User.Status);
        existing.SetRole(request.User.Role);

        await _repository.UpdateAsync(existing, cancellationToken);

        return _mapper.Map<UserDto>(existing);
    }
}


