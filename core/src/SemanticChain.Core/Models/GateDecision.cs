namespace SemanticChain.Core.Models;

public sealed record GateDecision(
    string CandidateId,
    bool Accepted,
    double Score,
    string? Reason = null,
    int? Rank = null,
    IReadOnlyDictionary<string, string>? Metadata = null);