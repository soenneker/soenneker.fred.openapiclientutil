using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Fred.HttpClients.Registrars;
using Soenneker.Fred.OpenApiClientUtil.Abstract;

namespace Soenneker.Fred.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class FredOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="FredOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddFredOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddFredOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IFredOpenApiClientUtil, FredOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="FredOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddFredOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddFredOpenApiHttpClientAsSingleton()
                .TryAddScoped<IFredOpenApiClientUtil, FredOpenApiClientUtil>();

        return services;
    }
}
