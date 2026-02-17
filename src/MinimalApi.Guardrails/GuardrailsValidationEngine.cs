using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Http;

namespace MinimalApi.Guardrails;

internal sealed class GuardrailsValidationEngine
{
    private readonly IServiceProvider _services;
    private readonly FluentValidationAdapter _fluentValidation;

    public GuardrailsValidationEngine(IServiceProvider services, FluentValidationAdapter fluentValidation)
    {
        _services = services;
        _fluentValidation = fluentValidation;
    }

    public Dictionary<string, string[]> Validate(EndpointFilterInvocationContext context)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var methodInfo = context.HttpContext.GetEndpoint()?.Metadata.OfType<MethodInfo>().FirstOrDefault();
        var parameters = methodInfo?.GetParameters() ?? Array.Empty<ParameterInfo>();
        for (var i = 0; i < parameters.Length && i < context.Arguments.Count; i++)
        {
            var parameter = parameters[i];
            var value = context.Arguments[i];
            ValidateParameter(parameter, value, errors);
        }

        return errors.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Distinct().ToArray());
    }

    private void ValidateParameter(ParameterInfo parameter, object? value, Dictionary<string, List<string>> errors)
    {
        var paramName = parameter.Name ?? "parameter";
        var validationAttributes = parameter.GetCustomAttributes<ValidationAttribute>(true).ToArray();
        if (validationAttributes.Length > 0)
        {
            var validationContext = new ValidationContext(value ?? new object())
            {
                MemberName = paramName
            };

            var results = new List<ValidationResult>();
            Validator.TryValidateValue(value, validationContext, results, validationAttributes);
            AddResults(results, paramName, errors);
        }

        if (value is null)
        {
            return;
        }

        var valueType = value.GetType();
        if (ShouldSkipType(valueType))
        {
            return;
        }

        var visited = new HashSet<object>(ReferenceEqualityComparer.Instance);
        ValidateObjectGraph(value, paramName, errors, visited);

        if (_fluentValidation.TryValidate(_services, value, out var fluentErrors))
        {
            foreach (var (propertyName, message) in fluentErrors)
            {
                var key = CombinePath(paramName, propertyName);
                AddError(errors, key, message);
            }
        }
    }

    private void ValidateObjectGraph(
        object instance,
        string path,
        Dictionary<string, List<string>> errors,
        HashSet<object> visited)
    {
        if (!visited.Add(instance))
        {
            return;
        }

        var results = new List<ValidationResult>();
        var context = new ValidationContext(instance, _services, null);
        Validator.TryValidateObject(instance, context, results, validateAllProperties: true);
        AddResults(results, path, errors);

        var type = instance.GetType();
        foreach (var property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (!property.CanRead || property.GetIndexParameters().Length > 0)
            {
                continue;
            }

            var value = property.GetValue(instance);
            if (value is null)
            {
                continue;
            }

            var propertyType = property.PropertyType;
            if (ShouldSkipType(propertyType))
            {
                continue;
            }

            if (value is IEnumerable enumerable && value is not string)
            {
                var index = 0;
                foreach (var item in enumerable)
                {
                    if (item is null)
                    {
                        index++;
                        continue;
                    }

                    var itemType = item.GetType();
                    if (ShouldSkipType(itemType))
                    {
                        index++;
                        continue;
                    }

                    var itemPath = $"{CombinePath(path, property.Name)}[{index}]";
                    ValidateObjectGraph(item, itemPath, errors, visited);
                    index++;
                }

                continue;
            }

            var nestedPath = CombinePath(path, property.Name);
            ValidateObjectGraph(value, nestedPath, errors, visited);
        }
    }

    private static void AddResults(IEnumerable<ValidationResult> results, string path, Dictionary<string, List<string>> errors)
    {
        foreach (var result in results)
        {
            var memberNames = result.MemberNames?.ToArray() ?? Array.Empty<string>();
            if (memberNames.Length == 0)
            {
                AddError(errors, path, result.ErrorMessage ?? "Validation failed.");
                continue;
            }

            foreach (var memberName in memberNames)
            {
                var key = CombinePath(path, memberName);
                AddError(errors, key, result.ErrorMessage ?? "Validation failed.");
            }
        }
    }

    private static void AddError(Dictionary<string, List<string>> errors, string key, string message)
    {
        if (!errors.TryGetValue(key, out var list))
        {
            list = new List<string>();
            errors[key] = list;
        }

        list.Add(message);
    }

    private static string CombinePath(string path, string? memberName)
    {
        if (string.IsNullOrWhiteSpace(memberName))
        {
            return path;
        }

        if (string.IsNullOrWhiteSpace(path))
        {
            return memberName;
        }

        return $"{path}.{memberName}";
    }

    private static bool ShouldSkipType(Type type)
    {
        if (IsSimpleType(type))
        {
            return true;
        }

        if (typeof(HttpContext).IsAssignableFrom(type))
        {
            return true;
        }

        if (typeof(Stream).IsAssignableFrom(type))
        {
            return true;
        }

        if (typeof(IFormFile).IsAssignableFrom(type))
        {
            return true;
        }

        if (typeof(IFormFileCollection).IsAssignableFrom(type))
        {
            return true;
        }

        return false;
    }

    private static bool IsSimpleType(Type type)
    {
        if (type.IsPrimitive || type.IsEnum)
        {
            return true;
        }

        var simpleTypes = new[]
        {
            typeof(string),
            typeof(decimal),
            typeof(DateTime),
            typeof(DateTimeOffset),
            typeof(DateOnly),
            typeof(TimeOnly),
            typeof(Guid),
            typeof(Uri),
            typeof(CancellationToken)
        };

        return simpleTypes.Contains(type);
    }

    private sealed class ReferenceEqualityComparer : IEqualityComparer<object>
    {
        public static readonly ReferenceEqualityComparer Instance = new();
        public new bool Equals(object? x, object? y) => ReferenceEquals(x, y);
        public int GetHashCode(object obj) => RuntimeHelpers.GetHashCode(obj);
    }
}
