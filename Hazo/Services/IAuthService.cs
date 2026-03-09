using Hazo.Models;

namespace Hazo.Services;

public interface IAuthService
{
    Task<User?> LoginAsync(string login, string password);
    User? CurrentUser { get; }
    void Logout();
    event Action? AuthStateChanged;
}
