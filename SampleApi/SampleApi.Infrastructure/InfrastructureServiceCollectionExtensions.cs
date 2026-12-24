using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SampleApi.Infrastructure.DependencyInjection;

namespace SampleApi.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddInfrastructureConfiguration(configuration)
            .AddInfrastructurePersistence()
            .AddInfrastructureRepositories()
            .AddInfrastructureServices();

        return services;
    }
}