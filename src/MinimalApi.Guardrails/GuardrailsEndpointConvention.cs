using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Options;

namespace MinimalApi.Guardrails;

internal static class GuardrailsEndpointConvention
{
    public static readonly Action<EndpointBuilder> Apply = builder =>
    {
        if (builder.Metadata.Any(m => m is GuardrailsAppliedMetadata))
        {
            return;
        }

        if (builder.Metadata.Any(m => m is GuardrailsDisabledMetadata))
        {
            return;
        }

        builder.Metadata.Add(GuardrailsAppliedMetadata.Instance);
        builder.FilterFactories.Add(GuardrailsEndpointFilterFactory.Create);

        var services = builder.ApplicationServices;
        var options = services?.GetService(typeof(IOptions<GuardrailsOptions>)) as IOptions<GuardrailsOptions>;
        if (options is null)
        {
            return;
        }

        GuardrailsOpenApiEnricher.TryEnrich(builder, options.Value, services);
    };
}
