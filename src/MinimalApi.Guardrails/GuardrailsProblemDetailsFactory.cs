using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MinimalApi.Guardrails;

internal static class GuardrailsProblemDetailsFactory
{
    public static ProblemDetails CreateBindingProblem(
        HttpContext context,
        GuardrailsOptions options,
        string message,
        IDictionary<string, string[]>? errors = null)
    {
        ProblemDetails details;
        if (errors is null)
        {
            details = new ProblemDetails
            {
                Status = options.BindingErrorStatusCode,
                Title = options.BindingProblemDetailsTitle,
                Type = options.ProblemDetailsTypeUri,
                Detail = message
            };
        }
        else
        {
            details = new ValidationProblemDetails(errors)
            {
                Status = options.BindingErrorStatusCode,
                Title = options.BindingProblemDetailsTitle,
                Type = options.ProblemDetailsTypeUri,
                Detail = message
            };
        }

        AddTraceId(context, options, details);
        return options.CustomizeProblemDetails?.Invoke(context, details) ?? details;
    }

    public static ProblemDetails CreateValidationProblem(
        HttpContext context,
        GuardrailsOptions options,
        IDictionary<string, string[]> errors)
    {
        var details = new ValidationProblemDetails(errors)
        {
            Status = options.ValidationErrorStatusCode,
            Title = options.ProblemDetailsTitle,
            Type = options.ProblemDetailsTypeUri
        };

        AddTraceId(context, options, details);
        return options.CustomizeProblemDetails?.Invoke(context, details) ?? details;
    }

    private static void AddTraceId(HttpContext context, GuardrailsOptions options, ProblemDetails details)
    {
        if (!options.IncludeTraceId)
        {
            return;
        }

        if (!details.Extensions.ContainsKey("traceId"))
        {
            details.Extensions["traceId"] = context.TraceIdentifier;
        }
    }
}
