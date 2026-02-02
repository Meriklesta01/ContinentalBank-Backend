namespace ContinentalBank.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty; // Demo only

    // Navigation
    public List<Account> Accounts { get; set; } = new();
}
