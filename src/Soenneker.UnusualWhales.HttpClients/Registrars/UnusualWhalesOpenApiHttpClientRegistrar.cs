using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.UnusualWhales.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Registrar;

namespace Soenneker.UnusualWhales.HttpClients.Registrars;

/// <summary>
/// Registers the OpenAPI HttpClient wrapper for dependency injection.
/// </summary>
public static class UnusualWhalesOpenApiHttpClientRegistrar
{
    /// <summary>
    /// Adds <see cref="UnusualWhalesOpenApiHttpClient"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddUnusualWhalesOpenApiHttpClientAsSingleton(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddSingleton<IUnusualWhalesOpenApiHttpClient, UnusualWhalesOpenApiHttpClient>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="UnusualWhalesOpenApiHttpClient"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddUnusualWhalesOpenApiHttpClientAsScoped(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddScoped<IUnusualWhalesOpenApiHttpClient, UnusualWhalesOpenApiHttpClient>();

        return services;
    }
}
