using ContinentalBank.Api.Data;
using ContinentalBank.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ContinentalBank.Api.Services;

public class EfTransactionService : ITransactionService
{
    private readonly AppDbContext _db;

    public EfTransactionService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Transaction>> GetByAccountAsync(int accountId)
    {
        return await _db.Transactions
            .AsNoTracking()
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.CreatedAtUtc)
            .ToListAsync();
    }

    public async Task<Transaction> CreateAsync(int accountId, decimal amount, string type, string description)
    {
        var account = await _db.Accounts.FirstOrDefaultAsync(a => a.Id == accountId);
        if (account is null)
        {
            throw new InvalidOperationException("Account not found.");
        }

        // Basic balance update logic
        var normalizedType = (type ?? string.Empty).Trim();
        if (string.Equals(normalizedType, "Deposit", StringComparison.OrdinalIgnoreCase))
        {
            account.Balance += amount;
        }
        else if (string.Equals(normalizedType, "Withdraw", StringComparison.OrdinalIgnoreCase))
        {
            account.Balance -= amount;
        }

        var tx = new Transaction
        {
            AccountId = accountId,
            Amount = amount,
            Type = normalizedType,
            Description = description?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.Transactions.Add(tx);
        await _db.SaveChangesAsync();
        return tx;
    }
}
