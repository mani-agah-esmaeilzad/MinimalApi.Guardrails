using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MinimalApi.Guardrails;

/// <summary>
/// Options to control guardrails behavior for Minimal APIs.
/// </summary>
public sealed class GuardrailsOptions
{
    /// <summary>
    /// Gets or sets the status code used for validation failures.
    /// Defaults to 400.
    /// </summary>
    public int ValidationErrorStatusCode { get; set; } = StatusCodes.Status400BadRequest;

    /// <summary>
    /// Gets or sets the status code used for binding and parsing failures.
    /// Defaults to 400.
    /// </summary>
    public int BindingErrorStatusCode { get; set; } = StatusCodes.Status400BadRequest;

    /// <summary>
    /// Gets or sets a value indicating whether trace identifiers are included in problem details.
    /// Defaults to true.
    /// </summary>
    public bool IncludeTraceId { get; set; } = true;

    /// <summary>
    /// Gets or sets the problem details type URI.
    /// If null, the default value is used.
    /// </summary>
    public string? ProblemDetailsTypeUri { get; set; }

    /// <summary>
    /// Gets or sets the title used for validation problem details.
    /// Defaults to "One or more validation errors occurred.".
    /// </summary>
    public string? ProblemDetailsTitle { get; set; } = "One or more validation errors occurred.";

    /// <summary>
    /// Gets or sets the title used for binding and parsing problem details.
    /// Defaults to "The request could not be processed.".
    /// </summary>
    public string? BindingProblemDetailsTitle { get; set; } = "The request could not be processed.";

    /// <summary>
    /// Gets or sets a callback to customize the produced <see cref="ProblemDetails"/>.
    /// </summary>
    public Func<HttpContext, ProblemDetails, ProblemDetails>? CustomizeProblemDetails { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether OpenAPI metadata should be enriched.
    /// Defaults to true and is skipped when OpenAPI services are not available.
    /// </summary>
    public bool EnableOpenApiEnrichment { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether binding errors should be converted to ProblemDetails.
    /// Defaults to true.
    /// </summary>
    public bool HandleBindingErrors { get; set; } = true;
}
