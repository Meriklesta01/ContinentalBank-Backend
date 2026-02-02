using ContinentalBank.Api.Data;
using ContinentalBank.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ContinentalBank.Api.Services;

public class EfAccountService : IAccountService
{
    private readonly AppDbContext _db;

    public EfAccountService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Account>> GetByUserAsync(int userId)
    {
        return await _db.Accounts
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderBy(a => a.Id)
            .ToListAsync();
    }

    public async Task<Account?> GetByIdAsync(int id)
    {
        return await _db.Accounts.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Account> CreateAsync(int userId, string name, string currency, decimal initialBalance)
    {
        var userExists = await _db.Users.AnyAsync(u => u.Id == userId);
        if (!userExists)
        {
            throw new InvalidOperationException("User not found.");
        }

        var account = new Account
        {
            UserId = userId,
            Name = name.Trim(),
            Currency = string.IsNullOrWhiteSpace(currency) ? "EUR" : currency.Trim().ToUpperInvariant(),
            Balance = initialBalance
        };

        _db.Accounts.Add(account);
        await _db.SaveChangesAsync();
        return account;
    }

    public async Task<Account?> UpdateAsync(int id, string name, string currency)
    {
        var account = await _db.Accounts.FirstOrDefaultAsync(a => a.Id == id);
        if (account is null) return null;

        account.Name = name.Trim();
        account.Currency = string.IsNullOrWhiteSpace(currency) ? account.Currency : currency.Trim().ToUpperInvariant();

        await _db.SaveChangesAsync();
        return account;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var account = await _db.Accounts.FirstOrDefaultAsync(a => a.Id == id);
        if (account is null) return false;

        _db.Accounts.Remove(account);
        await _db.SaveChangesAsync();
        return true;
    }
}
