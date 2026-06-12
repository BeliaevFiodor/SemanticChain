using SemanticChain.Core.Models;

namespace SemanticChain.Application.Models;

public sealed record PipelineResolution(
    Profile Profile,
    PipelineSpec Pipeline,
    IReadOnlyList<StageSpec> OrderedStages);