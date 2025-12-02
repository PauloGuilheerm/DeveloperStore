namespace DeveloperStore.Domain.Auth;

using DeveloperStore.Domain.Entities;

public interface IAuthService
{
    Task<User?> ValidateUserAsync(string username, string password, CancellationToken cancellationToken = default);

    string GenerateToken(User user, DateTime? expires = null);
}


