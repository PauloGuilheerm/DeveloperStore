namespace DeveloperStore.Domain.ValueObjects;

public class Address
{
    public string City { get; }
    public string Street { get; }
    public int Number { get; }
    public string Zipcode { get; }
    public Geolocation Geolocation { get; }

    private Address()
    {
    }

    public Address(
        string city,
        string street,
        int number,
        string zipcode,
        Geolocation geolocation)
    {
        City = city ?? string.Empty;
        Street = street ?? string.Empty;
        Number = number;
        Zipcode = zipcode ?? string.Empty;
        Geolocation = geolocation ?? new Geolocation(string.Empty, string.Empty);
    }
}


