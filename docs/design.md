# Design

## Goals

- Consistent validation across Minimal API inputs.
- Uniform RFC 7807 responses for validation and binding errors.
- Minimal dependencies and predictable behavior.

## Core Approach

Guardrails uses endpoint filters to intercept handler execution and validate bound arguments. Filters give access to the resolved arguments and avoid re-implementing model binding.

For global enablement, guardrails applies endpoint conventions to route entries so all Minimal API endpoints receive the filter. This requires reflection over internal routing data structures.

## Binding Errors

Minimal APIs typically return different responses for binding and parsing failures. Guardrails opts into `RouteHandlerOptions.ThrowOnBadRequest`, then catches `BadHttpRequestException` and `JsonException` in middleware to emit consistent ProblemDetails.

## Optional FluentValidation

FluentValidation is invoked by reflection if its `IValidator<T>` interface is available and a validator is registered. The base package does not reference FluentValidation.

## Trimming and AOT Notes

- Endpoint convention application uses reflection on internal routing types, which may need additional trimming configuration in heavily trimmed apps.
- FluentValidation integration uses reflection and is best-effort.
