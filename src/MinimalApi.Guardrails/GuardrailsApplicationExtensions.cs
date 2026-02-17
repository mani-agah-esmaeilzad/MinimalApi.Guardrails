using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace MinimalApi.Guardrails;

/// <summary>
/// Extension methods to enable Minimal API guardrails.
/// </summary>
public static class GuardrailsApplicationExtensions
{
    /// <summary>
    /// Enables guardrails globally for Minimal APIs in the application.
    /// Call this after mapping endpoints and before <c>app.Run()</c>.
    /// </summary>
    /// <param name="app">The web application.</param>
    /// <returns>The web application.</returns>
    public static WebApplication UseMinimalApiGuardrails(this WebApplication app)
    {
        app.UseMiddleware<GuardrailsExceptionHandlingMiddleware>();
        GuardrailsEndpointConventionApplier.ApplyTo(app);
        return app;
    }

    /// <summary>
    /// Enables guardrails for a route group or endpoint builder.
    /// </summary>
    /// <typeparam name="TBuilder">The endpoint builder type.</typeparam>
    /// <param name="builder">The builder.</param>
    /// <returns>The builder for chaining.</returns>
    public static TBuilder WithMinimalApiGuardrails<TBuilder>(this TBuilder builder)
        where TBuilder : IEndpointConventionBuilder
    {
        builder.Add(GuardrailsEndpointConvention.Apply);
        builder.WithMetadata(GuardrailsEnabledMetadata.Instance);
        return builder;
    }

    /// <summary>
    /// Disables guardrails for a route group or endpoint builder.
    /// </summary>
    /// <typeparam name="TBuilder">The endpoint builder type.</typeparam>
    /// <param name="builder">The builder.</param>
    /// <returns>The builder for chaining.</returns>
    public static TBuilder DisableMinimalApiGuardrails<TBuilder>(this TBuilder builder)
        where TBuilder : IEndpointConventionBuilder
    {
        builder.WithMetadata(GuardrailsDisabledMetadata.Instance);
        return builder;
    }
}
