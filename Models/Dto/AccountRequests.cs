namespace ContinentalBank.Api.Models.Dto;

public record CreateAccountRequest(int UserId, string Name, string Currency, decimal InitialBalance);
public record UpdateAccountRequest(string Name, string Currency);
