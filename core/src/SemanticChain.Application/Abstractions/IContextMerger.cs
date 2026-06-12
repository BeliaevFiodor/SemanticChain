using SemanticChain.Core.Models;

namespace SemanticChain.Application.Abstractions;

public interface IContextMerger
{
    ContextBundle Merge(Profile profile, ContextBundle context, IReadOnlyDictionary<string, string>? overrides = null);
}