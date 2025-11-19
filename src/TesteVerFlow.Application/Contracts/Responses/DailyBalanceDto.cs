namespace TesteVerFlow.Application.Contracts.Responses;

public sealed record DailyBalanceDto(DateOnly Date, decimal TotalCredits, decimal TotalDebits, decimal Balance);
