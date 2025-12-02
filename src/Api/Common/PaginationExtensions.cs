using DeveloperStore.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace DeveloperStore.Api.Common;

public static class PaginationExtensions
{
    public static PagedResponse<TDestination> Paginated<TSource, TDestination>(
        this ControllerBase _,
        PagedResult<TSource> result,
        Func<TSource, TDestination> projector)
    {
        var data = result.Data.Select(projector);

        return new PagedResponse<TDestination>
        {
            Data = data,
            TotalItems = result.TotalItems,
            CurrentPage = result.CurrentPage,
            TotalPages = result.TotalPages
        };
    }
}


