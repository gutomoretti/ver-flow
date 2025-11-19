namespace TesteVerFlow.Domain.ValueObjects;

/// <summary>
/// Valor imutável que agrega o resultado consolidado diário.
/// </summary>
public sealed class DailyBalance
{
    public DateOnly Date { get; }
    public decimal TotalCredits { get; }
    public decimal TotalDebits { get; }
    public decimal Balance => TotalCredits - TotalDebits;

    public DailyBalance(DateOnly date, decimal totalCredits, decimal totalDebits)
    {
        Date = date;
        TotalCredits = decimal.Round(Math.Max(0, totalCredits), 2);
        TotalDebits = decimal.Round(Math.Max(0, totalDebits), 2);
    }
}
