using Microsoft.Extensions.DependencyInjection;
using SampleApi.Application.Interfaces.Services;
using SampleApi.Infrastructure.Services;

namespace SampleApi.Infrastructure.DependencyInjection;

internal static class DIService
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IEmailSender, MailKitEmailSender>();

        return services;
    }
}