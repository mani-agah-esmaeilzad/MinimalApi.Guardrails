using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace MinimalApi.Guardrails;

internal sealed class GuardrailsExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IOptions<GuardrailsOptions> _options;

    public GuardrailsExceptionHandlingMiddleware(RequestDelegate next, IOptions<GuardrailsOptions> options)
    {
        _next = next;
        _options = options;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex) when (IsBindingException(ex))
        {
            if (context.Response.HasStarted)
            {
                throw;
            }

            var options = _options.Value;
            if (!options.HandleBindingErrors)
            {
                throw;
            }

            var message = ex switch
            {
                BadHttpRequestException badRequest => badRequest.Message,
                JsonException json => json.Message,
                _ => "The request could not be processed."
            };

            var errors = new Dictionary<string, string[]>
            {
                ["$"] = new[] { message }
            };

            var problem = GuardrailsProblemDetailsFactory.CreateBindingProblem(context, options, message, errors);
            context.Response.StatusCode = problem.Status ?? options.BindingErrorStatusCode;
            await context.Response.WriteAsJsonAsync(
                problem,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: context.RequestAborted);
        }
    }

    private static bool IsBindingException(Exception ex)
        => ex is BadHttpRequestException || ex is JsonException;
}
