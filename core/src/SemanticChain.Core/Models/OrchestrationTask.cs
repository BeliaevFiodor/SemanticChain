namespace SemanticChain.Core.Models;

public sealed record OrchestrationTask(
    string Id,
    string Title,
    string? Description = null,
    string? Domain = null,
    string? Language = null,
    IReadOnlyDictionary<string, string>? Metadata = null);