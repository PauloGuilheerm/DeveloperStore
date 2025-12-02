namespace DeveloperStore.Domain.Entities;

using DeveloperStore.Domain.Enums;
using DeveloperStore.Domain.ValueObjects;

public class User
{
    public int Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string Username { get; private set; } = string.Empty;
    public string Password { get; private set; } = string.Empty;
    public Name Name { get; private set; } = null!;
    public Address Address { get; private set; } = null!;
    public string Phone { get; private set; } = string.Empty;
    public UserStatus Status { get; private set; }
    public UserRole Role { get; private set; }

    private User()
    {
    }

    public User(
        string email,
        string username,
        string password,
        Name name,
        Address address,
        string phone,
        UserStatus status,
        UserRole role)
    {
        SetEmail(email);
        SetUsername(username);
        SetPassword(password);
        SetName(name);
        SetAddress(address);
        SetPhone(phone);
        SetStatus(status);
        SetRole(role);
    }

    public void SetEmail(string email)
    {
        Email = string.IsNullOrWhiteSpace(email) ? throw new ArgumentException(nameof(email)) : email;
    }

    public void SetUsername(string username)
    {
        Username = string.IsNullOrWhiteSpace(username) ? throw new ArgumentException(nameof(username)) : username;
    }

    public void SetPassword(string password)
    {
        Password = string.IsNullOrWhiteSpace(password) ? throw new ArgumentException(nameof(password)) : password;
    }

    public void SetName(Name name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    public void SetAddress(Address address)
    {
        Address = address ?? throw new ArgumentNullException(nameof(address));
    }

    public void SetPhone(string phone)
    {
        Phone = phone ?? string.Empty;
    }

    public void SetStatus(UserStatus status)
    {
        Status = status;
    }

    public void SetRole(UserRole role)
    {
        Role = role;
    }
}


