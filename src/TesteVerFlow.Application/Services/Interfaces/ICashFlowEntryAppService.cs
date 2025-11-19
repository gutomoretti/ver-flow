using TesteVerFlow.Application.Contracts.Requests;
using TesteVerFlow.Application.Contracts.Responses;

namespace TesteVerFlow.Application.Services.Interfaces;

public interface ICashFlowEntryAppService
{
    Task<CashFlowEntryDto> RegisterAsync(CreateEntryRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CashFlowEntryDto>> GetByDateAsync(DateOnly date, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CashFlowEntryDto>> GetAllAsync(CancellationToken cancellationToken = default);
}
