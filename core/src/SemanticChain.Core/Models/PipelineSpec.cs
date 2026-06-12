namespace SemanticChain.Core.Models;

public sealed record PipelineSpec(
    string Id,
    string Name,
    string Version,
    string ProfileId,
    IReadOnlyList<StageSpec> Stages,
    IReadOnlyDictionary<string, string>? Settings = null);