using Microsoft.EntityFrameworkCore;
using Hazo.Data;
using Hazo.Models;

namespace Hazo.Services;

public class AuthService : IAuthService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public AuthService(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public User? CurrentUser { get; private set; }
    public event Action? AuthStateChanged;

    public async Task<User?> LoginAsync(string login, string password)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var user = await db.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Login == login && u.IsActive);

        if (user is null)
            return null;

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return null;

        CurrentUser = user;
        AuthStateChanged?.Invoke();
        return user;
    }

    public void Logout()
    {
        CurrentUser = null;
        AuthStateChanged?.Invoke();
    }
}
