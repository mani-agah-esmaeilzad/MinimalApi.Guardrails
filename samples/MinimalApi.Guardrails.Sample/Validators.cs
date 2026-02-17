using FluentValidation;

namespace MinimalApi.Guardrails.Sample;

public sealed class CreateWidgetRequestValidator : AbstractValidator<CreateWidgetRequest>
{
    public CreateWidgetRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .Must(name => !string.Equals(name, "legacy", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Name cannot be 'legacy'.");
    }
}
