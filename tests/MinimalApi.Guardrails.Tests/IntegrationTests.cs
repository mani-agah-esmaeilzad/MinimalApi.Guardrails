using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace MinimalApi.Guardrails.Tests;

public class IntegrationTests
{
    [Fact]
    public async Task Invalid_json_returns_problem_details()
    {
        await using var app = await CreateAppAsync();
        var client = app.GetTestClient();

        var response = await client.PostAsync("/widgets", new StringContent("{", Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
    }

    [Fact]
    public async Task Invalid_route_value_returns_problem_details()
    {
        await using var app = await CreateAppAsync();
        var client = app.GetTestClient();

        var response = await client.GetAsync("/widgets/not-a-guid");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Missing_required_query_returns_problem_details()
    {
        await using var app = await CreateAppAsync();
        var client = app.GetTestClient();

        var response = await client.GetAsync("/search");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
    }

    [Fact]
    public async Task Validation_errors_return_validation_problem_details()
    {
        await using var app = await CreateAppAsync(options =>
        {
            options.ValidationErrorStatusCode = StatusCodes.Status422UnprocessableEntity;
        });
        var client = app.GetTestClient();

        var response = await client.PostAsJsonAsync("/widgets", new WidgetRequest { Name = null });

        Assert.Equal((HttpStatusCode)422, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains("request.Name", problem!.Errors.Keys);
    }

    [Fact]
    public async Task Openapi_enrichment_adds_problem_response_metadata()
    {
        await using var app = await CreateAppAsync(options => { options.ValidationErrorStatusCode = 422; });

        var dataSources = ((IEndpointRouteBuilder)app).DataSources;
        var endpoint = dataSources.SelectMany(ds => ds.Endpoints).First(e => e.DisplayName?.Contains("/widgets") == true);
        var produces = endpoint.Metadata.OfType<Microsoft.AspNetCore.Http.Metadata.IProducesResponseTypeMetadata>().ToArray();

        Assert.Contains(produces, p => p.StatusCode == 422 && p.Type == typeof(ValidationProblemDetails));
        Assert.Contains(produces, p => p.StatusCode == 400 && p.Type == typeof(ProblemDetails));
    }

    private static async Task<WebApplication> CreateAppAsync(Action<GuardrailsOptions>? configure = null)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();

        builder.Services.AddMinimalApiGuardrails(configure);
        builder.Services.AddEndpointsApiExplorer();

        var app = builder.Build();

        app.MapPost("/widgets", (WidgetRequest request) => Results.Ok(request));
        app.MapGet("/widgets/{id}", (Guid id) => Results.Ok(new { id }));
        app.MapGet("/search", (Guid id) => Results.Ok(new { id }));

        app.UseMinimalApiGuardrails();

        await app.StartAsync();
        return app;
    }

    private sealed class WidgetRequest
    {
        [Required]
        public string? Name { get; init; }
    }
}
