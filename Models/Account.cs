namespace ContinentalBank.Api.Models;

public class Account
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty; // e.g., "Main"
    public string Currency { get; set; } = "EUR";
    public decimal Balance { get; set; }

    // Navigation
    public User? User { get; set; }
    public List<Transaction> Transactions { get; set; } = new();
}
