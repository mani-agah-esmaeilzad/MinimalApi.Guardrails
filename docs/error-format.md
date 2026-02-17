# Error Format

Guardrails returns RFC 7807 `ProblemDetails` or `ValidationProblemDetails` with a consistent shape.

## Validation errors

- `status` is `GuardrailsOptions.ValidationErrorStatusCode`.
- `title` is `GuardrailsOptions.ProblemDetailsTitle`.
- `type` is `GuardrailsOptions.ProblemDetailsTypeUri`.
- `errors` is a dictionary of `field -> string[]`.

Example:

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

## Binding and parsing errors

- `status` is `GuardrailsOptions.BindingErrorStatusCode`.
- `title` is `GuardrailsOptions.BindingProblemDetailsTitle`.
- `errors["$"]` contains the binding or parsing message.

Example:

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
