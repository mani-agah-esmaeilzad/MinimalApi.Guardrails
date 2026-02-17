# OpenAPI Enrichment

Guardrails adds `Produces` metadata for problem responses when OpenAPI services are available.

## How it works

- When `AddEndpointsApiExplorer` is registered, guardrails adds `ProducesResponseTypeMetadata` for `application/problem+json`.
- Both binding and validation problem responses are registered.

## Opt out

Set `EnableOpenApiEnrichment = false` in `GuardrailsOptions`.
