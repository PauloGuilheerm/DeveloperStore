namespace DeveloperStore.Application.Common.Pagination;

public class PagedRequest
{
    public int Page { get; init; } = 1;
    public int Size { get; init; } = 10;
    public string? Order { get; init; }
    public IDictionary<string, string> Filters { get; init; } = new Dictionary<string, string>();
}


