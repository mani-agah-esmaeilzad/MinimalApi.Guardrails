using System.ComponentModel.DataAnnotations;
using FluentValidation;
using MinimalApi.Guardrails;
using MinimalApi.Guardrails.Sample;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMinimalApiGuardrails(options =>
{
    options.ValidationErrorStatusCode = StatusCodes.Status422UnprocessableEntity;
    options.ProblemDetailsTypeUri = "https://httpstatuses.com/422";
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddValidatorsFromAssemblyContaining<CreateWidgetRequestValidator>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }))
    .DisableMinimalApiGuardrails();

app.MapPost("/widgets", (CreateWidgetRequest request) => Results.Created("/widgets/123", request));

app.MapGet("/widgets/{id}", (Guid id) => Results.Ok(new { id }));

app.MapGet("/search", ([Range(1, 50)] int page, [StringLength(20)] string? q) =>
    Results.Ok(new { page, q }));

app.UseSwagger();
app.UseSwaggerUI();
app.UseMinimalApiGuardrails();

app.Run();
