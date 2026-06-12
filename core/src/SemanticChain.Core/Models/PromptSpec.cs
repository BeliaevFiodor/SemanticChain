namespace SemanticChain.Core.Models;

public sealed record PromptSpec(
    string Id,
    string Version,
    string Template,
    IReadOnlyDictionary<string, string>? Parameters = null);