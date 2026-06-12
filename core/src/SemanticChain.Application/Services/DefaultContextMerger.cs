using SemanticChain.Application.Abstractions;
using SemanticChain.Core.Models;

namespace SemanticChain.Application.Services;

public sealed class DefaultContextMerger : IContextMerger
{
    public ContextBundle Merge(Profile profile, ContextBundle context, IReadOnlyDictionary<string, string>? overrides = null)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(context);

        var mergedVariables = MergeDictionaries(profile.Defaults, context.Variables, overrides);
        var mergedNotes = context.Notes ?? Array.Empty<string>();

        return new ContextBundle(
            context.Task,
            context.Dna,
            mergedVariables,
            mergedNotes.ToArray());
    }

    private static IReadOnlyDictionary<string, string> MergeDictionaries(
        IReadOnlyDictionary<string, string>? profileDefaults,
        IReadOnlyDictionary<string, string>? contextVariables,
        IReadOnlyDictionary<string, string>? overrides)
    {
        var merged = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (profileDefaults is not null)
        {
            foreach (var item in profileDefaults)
            {
                merged[item.Key] = item.Value;
            }
        }

        if (contextVariables is not null)
        {
            foreach (var item in contextVariables)
            {
                merged[item.Key] = item.Value;
            }
        }

        if (overrides is not null)
        {
            foreach (var item in overrides)
            {
                merged[item.Key] = item.Value;
            }
        }

        return merged;
    }
}