using AutoMapper;
using DeveloperStore.Application.Users.Dtos;
using DeveloperStore.Domain.Common;
using DeveloperStore.Domain.Repositories;
using MediatR;

namespace DeveloperStore.Application.Users.Queries;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, PagedResult<UserDto>>
{
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;

    public GetUsersQueryHandler(IUserRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var paged = await _repository.GetPagedAsync(
            request.Page,
            request.Size,
            request.Order,
            request.Filters,
            cancellationToken);

        var data = _mapper.Map<IReadOnlyCollection<UserDto>>(paged.Data);

        return new PagedResult<UserDto>(data, paged.TotalItems, paged.CurrentPage, paged.TotalPages);
    }
}


