namespace SemanticChain.Core.Models;

public sealed record Candidate(
    string Id,
    string StageId,
    string AgentId,
    string Content,
    double Score = 0,
    int Rank = 0,
    DateTimeOffset GeneratedAtUtc = default,
    IReadOnlyDictionary<string, string>? Metadata = null);