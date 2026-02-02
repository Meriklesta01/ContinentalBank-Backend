using ContinentalBank.Api.Models;

namespace ContinentalBank.Api.Services;

public class InMemoryAccountService : IAccountService
{
    private readonly object _lock = new();
    private int _nextId = 1;
    private readonly List<Account> _accounts = new();

    public InMemoryAccountService()
    {
        // Seed demo accounts for demo user (Id=1)
        _accounts.Add(new Account { Id = _nextId++, UserId = 1, Name = "Main", Currency = "EUR", Balance = 1000m });
        _accounts.Add(new Account { Id = _nextId++, UserId = 1, Name = "Savings", Currency = "USD", Balance = 200m });
    }

    public Task<Account> CreateAsync(int userId, string name, string currency, decimal initialBalance)
    {
        lock (_lock)
        {
            var acc = new Account
            {
                Id = _nextId++,
                UserId = userId,
                Name = name,
                Currency = string.IsNullOrWhiteSpace(currency) ? "EUR" : currency,
                Balance = initialBalance
            };
            _accounts.Add(acc);
            return Task.FromResult(acc);
        }
    }

    public Task<bool> DeleteAsync(int id)
    {
        lock (_lock)
        {
            var idx = _accounts.FindIndex(a => a.Id == id);
            if (idx < 0) return Task.FromResult(false);
            _accounts.RemoveAt(idx);
            return Task.FromResult(true);
        }
    }

    public Task<Account?> GetByIdAsync(int id)
    {
        lock (_lock)
        {
            return Task.FromResult(_accounts.FirstOrDefault(a => a.Id == id));
        }
    }

    public Task<List<Account>> GetByUserAsync(int userId)
    {
        lock (_lock)
        {
            return Task.FromResult(_accounts.Where(a => a.UserId == userId).ToList());
        }
    }

    public Task<Account?> UpdateAsync(int id, string name, string currency)
    {
        lock (_lock)
        {
            var acc = _accounts.FirstOrDefault(a => a.Id == id);
            if (acc is null) return Task.FromResult<Account?>(null);

            if (!string.IsNullOrWhiteSpace(name)) acc.Name = name;
            if (!string.IsNullOrWhiteSpace(currency)) acc.Currency = currency;

            return Task.FromResult<Account?>(acc);
        }
    }

    // Used internally by the transaction service
    internal bool TryApplyDelta(int accountId, decimal delta)
    {
        lock (_lock)
        {
            var acc = _accounts.FirstOrDefault(a => a.Id == accountId);
            if (acc is null) return false;
            acc.Balance += delta;
            return true;
        }
    }
}
