using Microsoft.Extensions.DependencyInjection;
using SampleApi.Application.Interfaces.Repositories;
using SampleApi.Infrastructure.Repositories;

namespace SampleApi.Infrastructure.DependencyInjection;

internal static class DIRepository
{
    public static IServiceCollection AddInfrastructureRepositories(
        this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IActionTokenRepository, ActionTokenRepository>();

        return services;
    }
}