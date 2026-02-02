namespace ContinentalBank.Api.Models.Dto;

public record CreateTransactionRequest(int AccountId, decimal Amount, string Type, string Description);
