using Xunit;
using TesteVerFlow.Application.Contracts.Requests;
using TesteVerFlow.Application.Services;
using TesteVerFlow.Domain.Enums;
using TesteVerFlow.Infrastructure.Persistence;

namespace TesteVerFlow.Tests;

public class CashFlowEntryAppServiceTests
{
    private readonly InMemoryCashFlowEntryRepository _repository = new();

    [Fact]
    public async Task RegisterAsync_DeveAdicionarLancamento()
    {
        var service = new CashFlowEntryAppService(_repository);
        var request = new CreateEntryRequest(DateOnly.FromDateTime(DateTime.Today), "Venda balcão", 150m, EntryType.Credit);

        var dto = await service.RegisterAsync(request, CancellationToken.None);

        Assert.Equal(request.Description, dto.Description);
        Assert.Single(await _repository.GetAllAsync());
    }

    [Fact]
    public async Task RegisterAsync_ComDescricaoInvalida_DeveGerarExcecao()
    {
        var service = new CashFlowEntryAppService(_repository);
        var request = new CreateEntryRequest(DateOnly.FromDateTime(DateTime.Today), " ", 10m, EntryType.Credit);

        await Assert.ThrowsAsync<ArgumentException>(() => service.RegisterAsync(request, CancellationToken.None));
    }
}
