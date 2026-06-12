namespace SemanticChain.Core.Models;

public sealed record AgentSpec(
    string Id,
    string Name,
    string? Model = null,
    double Temperature = 0.7,
    int? MaxTokens = null,
    double Weight = 1.0,
    string? PromptVersion = null,
    IReadOnlyDictionary<string, string>? Settings = null);