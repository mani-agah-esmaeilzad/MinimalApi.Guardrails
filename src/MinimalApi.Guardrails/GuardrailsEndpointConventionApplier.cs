using System.Collections;
using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace MinimalApi.Guardrails;

internal static class GuardrailsEndpointConventionApplier
{
    private const string AppliedKey = "MinimalApi.Guardrails:GlobalConventionsApplied";

    public static void ApplyTo(WebApplication app)
    {
        var properties = ((IApplicationBuilder)app).Properties;
        if (properties.ContainsKey(AppliedKey))
        {
            return;
        }

        var dataSources = ((IEndpointRouteBuilder)app).DataSources;
        var applied = false;
        foreach (var dataSource in dataSources)
        {
            applied |= TryApplyToDataSource(dataSource);
        }

        if (applied)
        {
            properties[AppliedKey] = true;
        }
    }

    private static bool TryApplyToDataSource(EndpointDataSource dataSource)
    {
        var routeEntriesField = dataSource.GetType().GetField("_routeEntries", BindingFlags.Instance | BindingFlags.NonPublic);
        if (routeEntriesField?.GetValue(dataSource) is not IEnumerable routeEntries)
        {
            return false;
        }

        var applied = false;
        foreach (var entry in routeEntries)
        {
            applied |= ApplyToEntry(entry);
        }

        return applied;
    }

    private static bool ApplyToEntry(object entry)
    {
        var conventions = GetConventionCollection(entry, "Conventions");
        var applied = AddConvention(conventions);

        var finallyConventions = GetConventionCollection(entry, "FinallyConventions");
        applied |= AddConvention(finallyConventions);

        return applied;
    }

    private static IList? GetConventionCollection(object entry, string propertyName)
    {
        var entryType = entry.GetType();
        var property = entryType.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        if (property?.GetValue(entry) is IList fromProperty)
        {
            return fromProperty;
        }

        var field = entryType.GetField($"<{propertyName}>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);
        return field?.GetValue(entry) as IList;
    }

    private static bool AddConvention(IList? conventions)
    {
        if (conventions is null)
        {
            return false;
        }

        if (!conventions.Contains(GuardrailsEndpointConvention.Apply))
        {
            conventions.Add(GuardrailsEndpointConvention.Apply);
            return true;
        }

        return false;
    }
}
