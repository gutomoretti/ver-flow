using TesteVerFlow.Domain.Entities;
using TesteVerFlow.Domain.Enums;
using TesteVerFlow.Domain.ValueObjects;

namespace TesteVerFlow.Domain.Services;

/// <summary>
/// Serviço de domínio responsável pelas regras de consolidação diária.
/// </summary>
public sealed class DailyBalanceCalculator
{
    public DailyBalance Consolidate(DateOnly date, IEnumerable<CashFlowEntry> entries)
    {
        var filtered = entries.Where(e => e.Date == date).ToList();
        var credits = filtered.Where(e => e.Type == EntryType.Credit).Sum(e => e.Amount);
        var debits = filtered.Where(e => e.Type == EntryType.Debit).Sum(e => e.Amount);
        return new DailyBalance(date, credits, debits);
    }

    public IEnumerable<DailyBalance> ConsolidateAll(IEnumerable<CashFlowEntry> entries)
    {
        return entries
            .GroupBy(e => e.Date)
            .OrderBy(group => group.Key)
            .Select(group => Consolidate(group.Key, group));
    }
}
