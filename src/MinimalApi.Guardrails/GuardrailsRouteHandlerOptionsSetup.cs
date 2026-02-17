using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Options;

namespace MinimalApi.Guardrails;

internal sealed class GuardrailsRouteHandlerOptionsSetup : IConfigureOptions<RouteHandlerOptions>
{
    private readonly IOptions<GuardrailsOptions> _guardrailsOptions;

    public GuardrailsRouteHandlerOptionsSetup(IOptions<GuardrailsOptions> guardrailsOptions)
    {
        _guardrailsOptions = guardrailsOptions;
    }

    public void Configure(RouteHandlerOptions options)
    {
        if (_guardrailsOptions.Value.HandleBindingErrors)
        {
            options.ThrowOnBadRequest = true;
        }
    }
}
