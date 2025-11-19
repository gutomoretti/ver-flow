using Microsoft.Extensions.DependencyInjection;
using TesteVerFlow.Application.Services;
using TesteVerFlow.Application.Services.Interfaces;
using TesteVerFlow.Domain.Services;

namespace TesteVerFlow.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICashFlowEntryAppService, CashFlowEntryAppService>();
        services.AddScoped<IDailyConsolidatedAppService, DailyConsolidatedAppService>();
        services.AddSingleton<DailyBalanceCalculator>();
        return services;
    }
}
