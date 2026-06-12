using SemanticChain.Core.Models;

namespace SemanticChain.Application.Models;

public sealed record PipelineExecutionState(
    string RunId,
    Profile Profile,
    ContextBundle Context,
    IReadOnlyList<AgentExecutionResult> AgentRuns,
    IReadOnlyList<GateExecutionResult> GateRuns,
    IReadOnlyList<Candidate> SelectedCandidates,
    DateTimeOffset StartedAtUtc,
    DateTimeOffset CompletedAtUtc,
    IReadOnlyDictionary<string, string>? Metadata = null);