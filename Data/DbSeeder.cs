using ContinentalBank.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ContinentalBank.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        // Create schema if it does not exist.
        await db.Database.EnsureCreatedAsync();

        // Demo seed data (idempotent)
        if (!await db.Users.AnyAsync())
        {
            var demoUser = new User
            {
                Username = "demo",
                Password = "demo" // DEMO ONLY
            };

            db.Users.Add(demoUser);
            await db.SaveChangesAsync();

            var demoAccount = new Account
            {
                UserId = demoUser.Id,
                Name = "Main",
                Currency = "EUR",
                Balance = 1000m
            };

            db.Accounts.Add(demoAccount);
            await db.SaveChangesAsync();
        }
    }
}
