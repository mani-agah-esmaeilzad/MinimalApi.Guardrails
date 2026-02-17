# MinimalApi.Guardrails

Guardrails for ASP.NET Core Minimal APIs: unified validation, consistent ProblemDetails output, and optional OpenAPI enrichment.

**Why it exists**
- Minimal APIs are fast and flexible, but validation and binding failures can be inconsistent across inputs.
- This library makes validation predictable and returns RFC 7807 compliant responses for both validation and binding errors.

## Install

```bash
dotnet add package MinimalApi.Guardrails
```

## Quick Start

```csharp
using MinimalApi.Guardrails;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMinimalApiGuardrails(options =>
{
    options.ValidationErrorStatusCode = StatusCodes.Status422UnprocessableEntity;
    options.ProblemDetailsTypeUri = "https://httpstatuses.com/422";
});

var app = builder.Build();

app.MapPost("/widgets", (CreateWidgetRequest request) => Results.Ok(request));

app.UseMinimalApiGuardrails();

app.Run();
```

Opt out per endpoint:

```csharp
app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .DisableMinimalApiGuardrails();
```

Enable for a group:

```csharp
var v1 = app.MapGroup("/v1").WithMinimalApiGuardrails();
```

## Configuration

```csharp
builder.Services.AddMinimalApiGuardrails(options =>
{
    options.ValidationErrorStatusCode = StatusCodes.Status422UnprocessableEntity;
    options.BindingErrorStatusCode = StatusCodes.Status400BadRequest;
    options.IncludeTraceId = true;
    options.ProblemDetailsTypeUri = "https://example.test/problems/validation";
    options.ProblemDetailsTitle = "Validation failed";
    options.BindingProblemDetailsTitle = "Invalid request";
    options.HandleBindingErrors = true;
    options.CustomizeProblemDetails = (ctx, problem) =>
    {
        problem.Extensions["requestId"] = ctx.TraceIdentifier;
        return problem;
    };
});
```

## Example Output

Validation errors:

```json
{
  "type": "https://httpstatuses.com/422",
  "title": "One or more validation errors occurred.",
  "status": 422,
  "errors": {
    "request.Name": ["The Name field is required."],
    "request.Address.Line1": ["The Line1 field is required."]
  },
  "traceId": "00-acde0e40f1c2e5f3b3b2e89e1c8c6f67-7a5d5b2a8e6a8f4d-00"
}
```

Binding/parse errors:

```json
{
  "title": "The request could not be processed.",
  "status": 400,
  "errors": {
    "$": ["The value 'abc' is not valid."]
  },
  "traceId": "00-acde0e40f1c2e5f3b3b2e89e1c8c6f67-7a5d5b2a8e6a8f4d-00"
}
```

## Validation Behavior

- DataAnnotations are applied to body, query, route, and header parameters where attributes exist.
- Complex objects are validated recursively, including nested properties and collections.
- `IValidatableObject` is respected.
- FluentValidation is optional and is invoked if validators are registered. No hard dependency is required.

## OpenAPI

If OpenAPI services are registered (e.g. `AddEndpointsApiExplorer`), guardrails automatically adds:
- `Produces` metadata for `application/problem+json`
- `400` (binding) and `400/422` (validation, depending on options)

Disable enrichment by setting `EnableOpenApiEnrichment = false`.

## Compatibility

| Target | Status |
| --- | --- |
| net8.0 | Supported |
| net9.0 | Supported |

## FAQ

**Do I have to call `UseMinimalApiGuardrails` after mapping endpoints?**
Yes. Global guardrails attach to endpoints via conventions, so call it after `MapGet`/`MapPost` and before `Run`.

**Does this work with trimming/AOT?**
The library uses reflection for endpoint conventions and optional FluentValidation. See `docs/design.md` for details.

## Versioning and Release

- Update `Version` in `src/MinimalApi.Guardrails/MinimalApi.Guardrails.csproj`.
- Add a new entry to `CHANGELOG.md`.
- Tag the release: `git tag vX.Y.Z`.

## Publishing to NuGet

```bash
dotnet pack -c Release

dotnet nuget push src/MinimalApi.Guardrails/bin/Release/MinimalApi.Guardrails.*.nupkg \
  --api-key $NUGET_API_KEY \
  --source https://api.nuget.org/v3/index.json
```

## CI Status

- CI: `![CI](https://github.com/your-org/MinimalApi.Guardrails/actions/workflows/ci.yml/badge.svg)`
