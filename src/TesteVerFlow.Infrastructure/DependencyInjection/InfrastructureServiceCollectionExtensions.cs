using Microsoft.Extensions.DependencyInjection;
using TesteVerFlow.Domain.Repositories;
using TesteVerFlow.Infrastructure.Persistence;

namespace TesteVerFlow.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ICashFlowEntryRepository, InMemoryCashFlowEntryRepository>();
        return services;
    }
}
