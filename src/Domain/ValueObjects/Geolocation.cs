namespace DeveloperStore.Domain.ValueObjects;

public class Geolocation
{
    public string Lat { get; }
    public string Long { get; }

    private Geolocation()
    {
    }

    public Geolocation(string lat, string @long)
    {
        Lat = lat ?? string.Empty;
        Long = @long ?? string.Empty;
    }
}


