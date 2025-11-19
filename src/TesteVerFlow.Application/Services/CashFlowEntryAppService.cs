using TesteVerFlow.Application.Contracts.Requests;
using TesteVerFlow.Application.Contracts.Responses;
using TesteVerFlow.Application.Services.Interfaces;
using TesteVerFlow.Domain.Entities;
using TesteVerFlow.Domain.Repositories;

namespace TesteVerFlow.Application.Services;

/// <summary>
/// Orquestra o fluxo de cadastro e consulta de lançamentos.
/// </summary>
public sealed class CashFlowEntryAppService : ICashFlowEntryAppService
{
    private readonly ICashFlowEntryRepository _repository;

    public CashFlowEntryAppService(ICashFlowEntryRepository repository)
    {
        _repository = repository;
    }

    public async Task<CashFlowEntryDto> RegisterAsync(CreateEntryRequest request, CancellationToken cancellationToken = default)
    {
        if (!request.TryValidate(out var error))
        {
            throw new ArgumentException(error);
        }

        var entry = new CashFlowEntry(Guid.NewGuid(), request.Date, request.Description, request.Amount, request.Type);
        await _repository.AddAsync(entry, cancellationToken);
        return Map(entry);
    }

    public async Task<IReadOnlyCollection<CashFlowEntryDto>> GetByDateAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        var entries = await _repository.GetByDateAsync(date, cancellationToken);
        return entries.Select(Map).ToArray();
    }

    public async Task<IReadOnlyCollection<CashFlowEntryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entries = await _repository.GetAllAsync(cancellationToken);
        return entries.Select(Map).ToArray();
    }

    private static CashFlowEntryDto Map(CashFlowEntry entry)
        => new(entry.Id, entry.Date, entry.Description, entry.Amount, entry.Type);
}
