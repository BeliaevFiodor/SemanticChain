namespace SemanticChain.Core.Models;

public sealed record GateExecutionResult(
    string GateId,
    IReadOnlyList<GateDecision> Decisions,
    IReadOnlyList<Candidate> SelectedCandidates,
    DateTimeOffset EvaluatedAtUtc,
    IReadOnlyDictionary<string, string>? Metadata = null);