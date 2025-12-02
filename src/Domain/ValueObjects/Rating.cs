namespace DeveloperStore.Domain.ValueObjects;

public class Rating
{
    public double Rate { get; }
    public int Count { get; }

    private Rating()
    {
    }

    public Rating(double rate, int count)
    {
        if (rate < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rate));
        }

        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        Rate = rate;
        Count = count;
    }

    public static Rating Empty() => new(0, 0);
}


