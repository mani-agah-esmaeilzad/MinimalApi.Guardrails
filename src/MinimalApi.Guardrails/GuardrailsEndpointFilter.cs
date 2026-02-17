using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace MinimalApi.Guardrails;

internal sealed class GuardrailsEndpointFilter
{
    private readonly GuardrailsValidationEngine _validationEngine;
    private readonly IOptions<GuardrailsOptions> _options;

    public GuardrailsEndpointFilter(GuardrailsValidationEngine validationEngine, IOptions<GuardrailsOptions> options)
    {
        _validationEngine = validationEngine;
        _options = options;
    }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var endpoint = context.HttpContext.GetEndpoint();
        if (endpoint?.Metadata.GetMetadata<GuardrailsDisabledMetadata>() is not null)
        {
            return await next(context);
        }

        var errors = _validationEngine.Validate(context);
        if (errors.Count > 0)
        {
            var options = _options.Value;
            var problem = GuardrailsProblemDetailsFactory.CreateValidationProblem(context.HttpContext, options, errors);
            return Results.Problem(problem);
        }

        return await next(context);
    }
}
