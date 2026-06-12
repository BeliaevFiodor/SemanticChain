namespace SemanticChain.Core.Models;

public sealed record AgentExecutionResult(
    string AgentId,
    IReadOnlyList<Candidate> Candidates,
    TimeSpan Duration,
    DateTimeOffset ExecutedAtUtc,
    IReadOnlyDictionary<string, string>? Metadata = null);