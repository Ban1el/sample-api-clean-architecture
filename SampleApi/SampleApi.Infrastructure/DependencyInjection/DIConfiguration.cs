using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SampleApi.Infrastructure.Configurations;

namespace SampleApi.Infrastructure.DependencyInjection;

internal static class DIConfiguration
{
    public static IServiceCollection AddInfrastructureConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddValidatedOptions<DatabaseOptions>(configuration, DatabaseOptions.SectionName)
            .AddValidatedOptions<JwtOptions>(configuration, JwtOptions.SectionName)
            .AddValidatedOptions<EmailOptions>(configuration, EmailOptions.SectionName);

        return services;
    }

    private static IServiceCollection AddValidatedOptions<TOptions>(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName)
        where TOptions : class
    {
        services
            .AddOptions<TOptions>()
            .Bind(configuration.GetSection(sectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        return services;
    }
}