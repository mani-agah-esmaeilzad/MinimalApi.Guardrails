using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace MinimalApi.Guardrails;

/// <summary>
/// Service registration for Minimal API Guardrails.
/// </summary>
public static class GuardrailsServiceCollectionExtensions
{
    /// <summary>
    /// Adds Minimal API guardrails services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Optional configuration callback.</param>
    /// <returns>The service collection.</returns>
    public static IServiceCollection AddMinimalApiGuardrails(
        this IServiceCollection services,
        Action<GuardrailsOptions>? configure = null)
    {
        services.AddOptions<GuardrailsOptions>();

        if (configure is not null)
        {
            services.Configure(configure);
        }

        services.TryAddSingleton<GuardrailsValidationEngine>();
        services.TryAddSingleton<GuardrailsEndpointFilter>();
        services.TryAddSingleton<FluentValidationAdapter>();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IConfigureOptions<Microsoft.AspNetCore.Routing.RouteHandlerOptions>, GuardrailsRouteHandlerOptionsSetup>());

        return services;
    }
}
