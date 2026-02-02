using ContinentalBank.Api.Models;

namespace ContinentalBank.Api.Services;

public class InMemoryTransactionService : ITransactionService
{
    private readonly object _lock = new();
    private int _nextId = 1;
    private readonly List<Transaction> _transactions = new();
    private readonly InMemoryAccountService _accounts;

    public InMemoryTransactionService(IAccountService accounts)
    {
        // We register InMemoryAccountService for IAccountService, so this cast is safe.
        _accounts = (InMemoryAccountService)accounts;

        // Seed a couple of demo transactions for AccountId=1
        _transactions.Add(new Transaction { Id = _nextId++, AccountId = 1, Amount = 100m, Type = "Deposit", Description = "Initial deposit" });
        _transactions.Add(new Transaction { Id = _nextId++, AccountId = 1, Amount = -25m, Type = "Withdraw", Description = "ATM" });
    }

    public Task<List<Transaction>> GetByAccountAsync(int accountId)
    {
        lock (_lock)
        {
            return Task.FromResult(_transactions
                .Where(t => t.AccountId == accountId)
                .OrderByDescending(t => t.CreatedAtUtc)
                .ToList());
        }
    }

    public Task<Transaction> CreateAsync(int accountId, decimal amount, string type, string description)
    {
        lock (_lock)
        {
            // Apply balance changes for Deposit/Withdraw. For other types, we keep it simple.
            decimal delta = amount;
            if (type.Equals("Withdraw", StringComparison.OrdinalIgnoreCase))
                delta = -Math.Abs(amount);
            if (type.Equals("Deposit", StringComparison.OrdinalIgnoreCase))
                delta = Math.Abs(amount);

            if (!_accounts.TryApplyDelta(accountId, delta))
                throw new KeyNotFoundException("Account not found");

            var tx = new Transaction
            {
                Id = _nextId++,
                AccountId = accountId,
                Amount = delta,
                Type = type,
                Description = description,
                CreatedAtUtc = DateTime.UtcNow
            };
            _transactions.Add(tx);
            return Task.FromResult(tx);
        }
    }
}
