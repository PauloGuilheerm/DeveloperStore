namespace DeveloperStore.Domain.Entities;

public class Cart
{
    private readonly List<CartItem> _products = new();

    public int Id { get; private set; }
    public int UserId { get; private set; }
    public DateTime Date { get; private set; }
    public IReadOnlyCollection<CartItem> Products => _products.AsReadOnly();

    private Cart()
    {
    }

    public Cart(int userId, DateTime date, IEnumerable<CartItem> products)
    {
        SetUser(userId);
        SetDate(date);
        SetProducts(products);
    }

    public void SetUser(int userId)
    {
        if (userId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(userId));
        }

        UserId = userId;
    }

    public void SetDate(DateTime date)
    {
        Date = date;
    }

    public void SetProducts(IEnumerable<CartItem> products)
    {
        _products.Clear();
        if (products != null)
        {
            _products.AddRange(products);
        }
    }
}


