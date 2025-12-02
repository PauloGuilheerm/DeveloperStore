namespace DeveloperStore.Domain.Common;

public class PagedResult<T>
{
    public IReadOnlyCollection<T> Data { get; }
    public int TotalItems { get; }
    public int CurrentPage { get; }
    public int TotalPages { get; }

    public PagedResult(IReadOnlyCollection<T> data, int totalItems, int currentPage, int totalPages)
    {
        Data = data;
        TotalItems = totalItems;
        CurrentPage = currentPage;
        TotalPages = totalPages;
    }
}


