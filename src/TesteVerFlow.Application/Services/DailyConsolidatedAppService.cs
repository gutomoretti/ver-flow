using TesteVerFlow.Application.Contracts.Responses;
using TesteVerFlow.Application.Services.Interfaces;
using TesteVerFlow.Domain.Repositories;
using TesteVerFlow.Domain.Services;
using TesteVerFlow.Domain.ValueObjects;

namespace TesteVerFlow.Application.Services;

/// <summary>
/// Disponibiliza os consolidado diários consumindo o serviço de domínio apropriado.
/// </summary>
public sealed class DailyConsolidatedAppService : IDailyConsolidatedAppService
{
    private readonly ICashFlowEntryRepository _repository;
    private readonly DailyBalanceCalculator _calculator;

    public DailyConsolidatedAppService(
        ICashFlowEntryRepository repository,
        DailyBalanceCalculator calculator)
    {
        _repository = repository;
        _calculator = calculator;
    }

    public async Task<DailyBalanceDto?> GetByDateAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        var entries = await _repository.GetByDateAsync(date, cancellationToken);
        if (entries.Count == 0)
        {
            return null;
        }

        var balance = _calculator.Consolidate(date, entries);
        return Map(balance);
    }

    public async Task<IReadOnlyCollection<DailyBalanceDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entries = await _repository.GetAllAsync(cancellationToken);
        var balances = _calculator.ConsolidateAll(entries).Select(Map).ToArray();
        return balances;
    }

    private static DailyBalanceDto Map(DailyBalance balance)
        => new(balance.Date, balance.TotalCredits, balance.TotalDebits, balance.Balance);
}
