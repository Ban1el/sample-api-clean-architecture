using Microsoft.Extensions.DependencyInjection;
using SampleApi.Application.Interfaces.Common;
using SampleApi.Infrastructure.Persistence;

namespace SampleApi.Infrastructure.DependencyInjection;

internal static class DIPersistence
{
    public static IServiceCollection AddInfrastructurePersistence(
        this IServiceCollection services)
    {
        services.AddScoped<SqlUnitOfWork>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<SqlUnitOfWork>());

        return services;
    }
}