using System.Collections.Concurrent;
using TesteVerFlow.Domain.Entities;
using TesteVerFlow.Domain.Repositories;

namespace TesteVerFlow.Infrastructure.Persistence;

/// <summary>
/// Implementação simples apenas para o teste, mantendo os dados em memória.
/// </summary>
public sealed class InMemoryCashFlowEntryRepository : ICashFlowEntryRepository
{
    private readonly ConcurrentDictionary<Guid, CashFlowEntry> _entries = new();

    public Task AddAsync(CashFlowEntry entry, CancellationToken cancellationToken = default)
    {
        _entries[entry.Id] = entry;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyCollection<CashFlowEntry>> GetByDateAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        var items = _entries.Values.Where(e => e.Date == date).OrderBy(e => e.Description).ToArray();
        return Task.FromResult((IReadOnlyCollection<CashFlowEntry>)items);
    }

    public Task<IReadOnlyCollection<CashFlowEntry>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = _entries.Values.OrderBy(e => e.Date).ThenBy(e => e.Description).ToArray();
        return Task.FromResult((IReadOnlyCollection<CashFlowEntry>)items);
    }
}
