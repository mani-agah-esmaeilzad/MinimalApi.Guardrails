using System.Collections;
using System.Reflection;

namespace MinimalApi.Guardrails;

internal sealed class FluentValidationAdapter
{
    private static readonly string ValidatorGenericTypeName = "FluentValidation.IValidator`1, FluentValidation";

    public bool TryValidate(IServiceProvider services, object instance, out IReadOnlyList<(string PropertyName, string ErrorMessage)> failures)
    {
        failures = Array.Empty<(string, string)>();

        var validatorGenericType = Type.GetType(ValidatorGenericTypeName);
        if (validatorGenericType is null)
        {
            return false;
        }

        var instanceType = instance.GetType();
        var validatorType = validatorGenericType.MakeGenericType(instanceType);
        var validator = services.GetService(validatorType);
        if (validator is null)
        {
            return false;
        }

        var validateMethod = validatorType.GetMethod("Validate", new[] { instanceType });
        if (validateMethod is null)
        {
            return false;
        }

        var result = validateMethod.Invoke(validator, new[] { instance });
        if (result is null)
        {
            return false;
        }

        var errorsProperty = result.GetType().GetProperty("Errors", BindingFlags.Instance | BindingFlags.Public);
        if (errorsProperty?.GetValue(result) is not IEnumerable errors)
        {
            return true;
        }

        var list = new List<(string, string)>();
        foreach (var error in errors)
        {
            if (error is null)
            {
                continue;
            }

            var errorType = error.GetType();
            var propertyName = errorType.GetProperty("PropertyName")?.GetValue(error) as string;
            var errorMessage = errorType.GetProperty("ErrorMessage")?.GetValue(error) as string;

            if (string.IsNullOrWhiteSpace(errorMessage))
            {
                continue;
            }

            list.Add((propertyName ?? string.Empty, errorMessage));
        }

        failures = list;
        return true;
    }
}
