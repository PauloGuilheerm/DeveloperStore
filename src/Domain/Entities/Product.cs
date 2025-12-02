namespace DeveloperStore.Domain.Entities;

using DeveloperStore.Domain.ValueObjects;

public class Product
{
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public string Image { get; private set; } = string.Empty;
    public Rating Rating { get; private set; } = Rating.Empty();

    private Product()
    {
    }

    public Product(
        string title,
        decimal price,
        string description,
        string category,
        string image,
        Rating rating)
    {
        SetTitle(title);
        SetPrice(price);
        SetDescription(description);
        SetCategory(category);
        SetImage(image);
        SetRating(rating);
    }

    public void SetTitle(string title)
    {
        Title = string.IsNullOrWhiteSpace(title) ? throw new ArgumentException(nameof(title)) : title;
    }

    public void SetPrice(decimal price)
    {
        Price = price < 0 ? throw new ArgumentOutOfRangeException(nameof(price)) : price;
    }

    public void SetDescription(string description)
    {
        Description = description ?? string.Empty;
    }

    public void SetCategory(string category)
    {
        Category = string.IsNullOrWhiteSpace(category) ? throw new ArgumentException(nameof(category)) : category;
    }

    public void SetImage(string image)
    {
        Image = image ?? string.Empty;
    }

    public void SetRating(Rating rating)
    {
        Rating = rating ?? throw new ArgumentNullException(nameof(rating));
    }
}


