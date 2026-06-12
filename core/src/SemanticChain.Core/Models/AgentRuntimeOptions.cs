namespace SemanticChain.Core.Models;

public sealed record AgentRuntimeOptions(
    string? Model = null,
    double? Temperature = null,
    int? MaxTokens = null,
    IReadOnlyDictionary<string, string>? Overrides = null);