using ContinentalBank.Api.Models;

namespace ContinentalBank.Api.Services;

public class InMemoryUserService : IUserService
{
    private readonly object _lock = new();
    private int _nextId = 1;
    private readonly List<User> _users = new();

    public InMemoryUserService()
    {
        // Seed demo user
        _users.Add(new User { Id = _nextId++, Username = "demo", Password = "demo" });
    }

    public Task<User?> GetByIdAsync(int id)
    {
        lock (_lock)
        {
            return Task.FromResult(_users.FirstOrDefault(u => u.Id == id));
        }
    }

    public Task<User?> LoginAsync(string username, string password)
    {
        lock (_lock)
        {
            var user = _users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);

            return Task.FromResult(user);
        }
    }

    public Task<User> RegisterAsync(string username, string password)
    {
        lock (_lock)
        {
            if (_users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Username already exists");

            var user = new User { Id = _nextId++, Username = username, Password = password };
            _users.Add(user);
            return Task.FromResult(user);
        }
    }
}
