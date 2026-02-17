namespace MinimalApi.Guardrails;

internal sealed class GuardrailsEnabledMetadata
{
    public static readonly GuardrailsEnabledMetadata Instance = new();
    private GuardrailsEnabledMetadata() { }
}

internal sealed class GuardrailsDisabledMetadata
{
    public static readonly GuardrailsDisabledMetadata Instance = new();
    private GuardrailsDisabledMetadata() { }
}

internal sealed class GuardrailsAppliedMetadata
{
    public static readonly GuardrailsAppliedMetadata Instance = new();
    private GuardrailsAppliedMetadata() { }
}
