using TesteVerFlow.Domain.Enums;

namespace TesteVerFlow.Application.Contracts.Requests;

/// <summary>
/// Dados necessários para registrar um lançamento.
/// </summary>
public sealed record CreateEntryRequest(DateOnly Date, string Description, decimal Amount, EntryType Type)
{
    public bool TryValidate(out string? error)
    {
        if (string.IsNullOrWhiteSpace(Description))
        {
            error = "Descrição é obrigatória";
            return false;
        }

        if (Amount <= 0)
        {
            error = "Valor precisa ser positivo";
            return false;
        }

        error = null;
        return true;
    }
}
