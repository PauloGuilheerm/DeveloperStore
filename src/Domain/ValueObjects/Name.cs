namespace DeveloperStore.Domain.ValueObjects;

public class Name
{
    public string FirstName { get; }
    public string LastName { get; }

    private Name()
    {
    }

    public Name(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ArgumentException(nameof(firstName));
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new ArgumentException(nameof(lastName));
        }

        FirstName = firstName;
        LastName = lastName;
    }
}


