using SemanticChain.Core.Enums;

namespace SemanticChain.Core.Models;

public sealed record Profile(
    string Id,
    string Name,
    string? Description,
    DnaRequirement DnaRequirement,
    PipelineSpec Pipeline,
    IReadOnlyList<AgentSpec> Agents,
    IReadOnlyDictionary<string, string>? Defaults = null);