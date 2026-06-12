using SemanticChain.Core.Models;

namespace SemanticChain.Application.Models;

public sealed record PipelineRunResult(
    Profile Profile,
    RunSnapshot Snapshot,
    IReadOnlyList<Candidate> SelectedCandidates,
    MetricSet Metrics);