using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace MinimalApi.Guardrails;

internal static class GuardrailsEndpointFilterFactory
{
    public static EndpointFilterDelegate Create(EndpointFilterFactoryContext context, EndpointFilterDelegate next)
    {
        return invocationContext =>
        {
            var filter = context.ApplicationServices.GetRequiredService<GuardrailsEndpointFilter>();
            return filter.InvokeAsync(invocationContext, next);
        };
    }
}
