using System.ComponentModel.DataAnnotations;
using System.Reflection;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using MinimalApi.Guardrails;

namespace MinimalApi.Guardrails.Tests;

public class ValidationEngineTests
{
    [Fact]
    public void DataAnnotations_and_nested_validation_are_reported()
    {
        var services = new ServiceCollection().BuildServiceProvider();
        var engine = new GuardrailsValidationEngine(services, new FluentValidationAdapter());

        var model = new PersonRequest
        {
            Name = null,
            Age = 0,
            Address = new AddressRequest { Line1 = null }
        };

        var context = CreateContext(typeof(TestHandlers).GetMethod(nameof(TestHandlers.HandlePerson))!, model);

        var errors = engine.Validate(context);

        Assert.Contains("request.Name", errors.Keys);
        Assert.Contains("request.Age", errors.Keys);
        Assert.Contains("request.Address.Line1", errors.Keys);
    }

    [Fact]
    public void IValidatableObject_results_are_included()
    {
        var services = new ServiceCollection().BuildServiceProvider();
        var engine = new GuardrailsValidationEngine(services, new FluentValidationAdapter());

        var model = new ValidatedRequest { Code = "bad" };
        var context = CreateContext(typeof(TestHandlers).GetMethod(nameof(TestHandlers.HandleValidated))!, model);

        var errors = engine.Validate(context);

        Assert.Contains("request.Code", errors.Keys);
    }

    [Fact]
    public void FluentValidation_errors_are_included_when_validator_exists()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IValidator<FluentRequest>, FluentRequestValidator>();
        var provider = services.BuildServiceProvider();

        var engine = new GuardrailsValidationEngine(provider, new FluentValidationAdapter());
        var model = new FluentRequest { Name = string.Empty };
        var context = CreateContext(typeof(TestHandlers).GetMethod(nameof(TestHandlers.HandleFluent))!, model);

        var errors = engine.Validate(context);

        Assert.Contains("request.Name", errors.Keys);
    }

    private static EndpointFilterInvocationContext CreateContext(MethodInfo methodInfo, params object?[] args)
    {
        var httpContext = new DefaultHttpContext();
        var endpoint = new Endpoint(_ => Task.CompletedTask, new EndpointMetadataCollection(methodInfo), "test");
        httpContext.SetEndpoint(endpoint);
        return new DefaultEndpointFilterInvocationContext(httpContext, args);
    }

    private static class TestHandlers
    {
        public static IResult HandlePerson(PersonRequest request) => Results.Ok(request);
        public static IResult HandleValidated(ValidatedRequest request) => Results.Ok(request);
        public static IResult HandleFluent(FluentRequest request) => Results.Ok(request);
    }

    private sealed class PersonRequest
    {
        [Required]
        public string? Name { get; init; }

        [Range(1, 5)]
        public int Age { get; init; }

        [Required]
        public AddressRequest? Address { get; init; }
    }

    private sealed class AddressRequest
    {
        [Required]
        public string? Line1 { get; init; }
    }

    private sealed class ValidatedRequest : IValidatableObject
    {
        public string? Code { get; init; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Code == "bad")
            {
                yield return new ValidationResult("Code cannot be 'bad'.", new[] { nameof(Code) });
            }
        }
    }

    private sealed class FluentRequest
    {
        public string? Name { get; init; }
    }

    private sealed class FluentRequestValidator : AbstractValidator<FluentRequest>
    {
        public FluentRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
        }
    }
}
