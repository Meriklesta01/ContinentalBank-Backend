namespace ContinentalBank.Api.Models.Dto;

public record RegisterRequest(string Username, string Password);
public record LoginRequest(string Username, string Password);
