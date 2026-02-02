using ContinentalBank.Api.Models;

namespace ContinentalBank.Api.Services;

public interface IUserService
{
    Task<User> RegisterAsync(string username, string password);
    Task<User?> LoginAsync(string username, string password);
    Task<User?> GetByIdAsync(int id);
}

public interface IAccountService
{
    Task<List<Account>> GetByUserAsync(int userId);
    Task<Account?> GetByIdAsync(int id);
    Task<Account> CreateAsync(int userId, string name, string currency, decimal initialBalance);
    Task<Account?> UpdateAsync(int id, string name, string currency);
    Task<bool> DeleteAsync(int id);
}

public interface ITransactionService
{
    Task<List<Transaction>> GetByAccountAsync(int accountId);
    Task<Transaction> CreateAsync(int accountId, decimal amount, string type, string description);
}
