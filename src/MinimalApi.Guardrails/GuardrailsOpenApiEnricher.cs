using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;

namespace MinimalApi.Guardrails;

internal static class GuardrailsOpenApiEnricher
{
    public static void TryEnrich(EndpointBuilder builder, GuardrailsOptions options, IServiceProvider? services)
    {
        if (!options.EnableOpenApiEnrichment)
        {
            return;
        }

        if (services is null || services.GetService<IApiDescriptionGroupCollectionProvider>() is null)
        {
            return;
        }

        AddProduces(builder, options.ValidationErrorStatusCode, typeof(ValidationProblemDetails));
        AddProduces(builder, options.BindingErrorStatusCode, typeof(ProblemDetails));
    }

    private static void AddProduces(EndpointBuilder builder, int statusCode, Type responseType)
    {
        if (builder.Metadata.OfType<IProducesResponseTypeMetadata>().Any(m =>
            m.StatusCode == statusCode && m.Type == responseType))
        {
            return;
        }

        builder.Metadata.Add(new ProducesResponseTypeMetadata(statusCode, responseType, new[] { "application/problem+json" }));
    }
}
