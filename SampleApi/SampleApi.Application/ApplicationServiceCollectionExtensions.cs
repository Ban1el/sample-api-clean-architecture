using Microsoft.Extensions.DependencyInjection;
using SampleApi.Application.DependencyInjection;

namespace SampleApi.Application;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddApplicationServices();

        return services;
    }
}