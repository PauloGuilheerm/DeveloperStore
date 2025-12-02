namespace DeveloperStore.Application.Products.Dtos;

public class ProductDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string Description { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string Image { get; init; } = string.Empty;
    public RatingDto Rating { get; init; } = new();
}

public class RatingDto
{
    public double Rate { get; init; }
    public int Count { get; init; }
}


