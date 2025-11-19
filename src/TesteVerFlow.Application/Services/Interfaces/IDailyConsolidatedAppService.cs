using TesteVerFlow.Application.Contracts.Responses;

namespace TesteVerFlow.Application.Services.Interfaces;

public interface IDailyConsolidatedAppService
{
    Task<DailyBalanceDto?> GetByDateAsync(DateOnly date, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<DailyBalanceDto>> GetAllAsync(CancellationToken cancellationToken = default);
}
