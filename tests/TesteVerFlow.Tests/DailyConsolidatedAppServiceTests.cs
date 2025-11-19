using TesteVerFlow.Application.Services;
using TesteVerFlow.Domain.Entities;
using TesteVerFlow.Domain.Enums;
using TesteVerFlow.Domain.Services;
using TesteVerFlow.Infrastructure.Persistence;
using Xunit;

namespace TesteVerFlow.Tests;

public class DailyConsolidatedAppServiceTests
{
    [Fact]
    public async Task GetAllAsync_DeveRetornarConsolidadoAgrupado()
    {
        var repository = new InMemoryCashFlowEntryRepository();
        var today = DateOnly.FromDateTime(DateTime.Today);
        var service = new DailyConsolidatedAppService(repository, new DailyBalanceCalculator());

        await repository.AddAsync(new CashFlowEntry(Guid.NewGuid(), today, "Pix cliente", 200m, EntryType.Credit));
        await repository.AddAsync(new CashFlowEntry(Guid.NewGuid(), today, "Compra insumos", 50m, EntryType.Debit));

        var totals = await service.GetAllAsync();

        Assert.Single(totals);
        var balance = totals.First();
        Assert.Equal(200m, balance.TotalCredits);
        Assert.Equal(50m, balance.TotalDebits);
        Assert.Equal(150m, balance.Balance);
    }
}
