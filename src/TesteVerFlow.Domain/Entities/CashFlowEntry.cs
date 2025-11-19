using TesteVerFlow.Domain.Enums;

namespace TesteVerFlow.Domain.Entities;

/// <summary>
/// Agregado que representa um lançamento único do fluxo de caixa.
/// </summary>
public class CashFlowEntry
{
    public Guid Id { get; }
    public DateOnly Date { get; }
    public string Description { get; }
    public decimal Amount { get; }
    public EntryType Type { get; }

    public CashFlowEntry(Guid id, DateOnly date, string description, decimal amount, EntryType type)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Descrição não pode ser vazia", nameof(description));
        }

        if (amount <= 0)
        {
            throw new ArgumentException("Valor do lançamento precisa ser positivo", nameof(amount));
        }

        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        Date = date;
        Description = description.Trim();
        Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        Type = type;
    }

    /// <summary>
    /// Retorna o valor já considerando se é débito ou crédito.
    /// </summary>
    public decimal GetSignedAmount() => Amount * (int)Type;
}
