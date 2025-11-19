using TesteVerFlow.Domain.Entities;

namespace TesteVerFlow.Domain.Repositories;

/// <summary>
/// Porta de saída para persistir e consultar lançamentos.
/// </summary>
public interface ICashFlowEntryRepository
{
    Task AddAsync(CashFlowEntry entry, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CashFlowEntry>> GetByDateAsync(DateOnly date, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CashFlowEntry>> GetAllAsync(CancellationToken cancellationToken = default);
}
