using SemanticChain.Core.Enums;

namespace SemanticChain.Core.Models;

public sealed record StageSpec(
    string Id,
    string Name,
    StageKind Kind,
    string? AgentId = null,
    string? GateId = null,
    bool Enabled = true,
    int Order = 0,
    IReadOnlyDictionary<string, string>? Settings = null);