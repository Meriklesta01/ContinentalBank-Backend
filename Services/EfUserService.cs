using ContinentalBank.Api.Data;
using ContinentalBank.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ContinentalBank.Api.Services;

/// <summary>
/// EF Core-backed user service. Password handling is DEMO-ONLY (plain text) to keep the coursework simple.
/// </summary>
public class EfUserService : IUserService
{
    private readonly AppDbContext _db;

    public EfUserService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<User> RegisterAsync(string username, string password)
    {
        username = username.Trim();

        var exists = await _db.Users.AnyAsync(u => u.Username == username);
        if (exists)
        {
            throw new InvalidOperationException("Username already exists.");
        }

        var user = new User
        {
            Username = username,
            Password = password // DEMO ONLY
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<User?> LoginAsync(string username, string password)
    {
        username = username.Trim();

        return await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
    }
}
