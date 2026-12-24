using Microsoft.Extensions.DependencyInjection;
using SampleApi.Application.Interfaces.Services;
using SampleApi.Application.Services;

namespace SampleApi.Application.DependencyInjection;

internal static class DIService
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}