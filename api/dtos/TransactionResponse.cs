namespace BlackCash.Api.dtos;

public record TransactionResponse
(
    int id,
    string description,
    decimal amount,
    DateTime Date,
    string type
);