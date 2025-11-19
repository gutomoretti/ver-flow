using TesteVerFlow.Domain.Enums;

namespace TesteVerFlow.Application.Contracts.Responses;

public sealed record CashFlowEntryDto(Guid Id, DateOnly Date, string Description, decimal Amount, EntryType Type);
