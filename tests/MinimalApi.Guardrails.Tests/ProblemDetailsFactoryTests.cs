using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MinimalApi.Guardrails.Tests;

public class ProblemDetailsFactoryTests
{
    [Fact]
    public void Validation_problem_details_respects_options()
    {
        var options = new GuardrailsOptions
        {
            ValidationErrorStatusCode = StatusCodes.Status422UnprocessableEntity,
            ProblemDetailsTitle = "Validation failed",
            ProblemDetailsTypeUri = "https://example.test/problems/validation"
        };

        var context = new DefaultHttpContext();
        context.TraceIdentifier = "trace-123";

        var errors = new Dictionary<string, string[]>
        {
            ["name"] = new[] { "Required" }
        };

        var problem = GuardrailsProblemDetailsFactory.CreateValidationProblem(context, options, errors);

        Assert.Equal(422, problem.Status);
        Assert.Equal("Validation failed", problem.Title);
        Assert.Equal("https://example.test/problems/validation", problem.Type);
        Assert.True(problem.Extensions.ContainsKey("traceId"));
    }

    [Fact]
    public void Trace_id_can_be_excluded()
    {
        var options = new GuardrailsOptions
        {
            IncludeTraceId = false
        };

        var context = new DefaultHttpContext();
        var problem = GuardrailsProblemDetailsFactory.CreateBindingProblem(context, options, "oops");

        Assert.False(problem.Extensions.ContainsKey("traceId"));
    }
}
