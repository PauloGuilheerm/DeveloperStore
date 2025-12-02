using DeveloperStore.Domain.Repositories;
using MediatR;

namespace DeveloperStore.Application.Carts.Commands;

public class DeleteCartCommandHandler : IRequestHandler<DeleteCartCommand, bool>
{
    private readonly ICartRepository _repository;

    public DeleteCartCommandHandler(ICartRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteCartCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        await _repository.DeleteAsync(existing, cancellationToken);
        return true;
    }
}


