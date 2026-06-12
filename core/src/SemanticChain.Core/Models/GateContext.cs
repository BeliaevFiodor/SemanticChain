namespace SemanticChain.Core.Models;

public sealed record GateContext(
    string GateId,
    string StageId,
    IReadOnlyList<Candidate> Candidates,
    IReadOnlyDictionary<string, string>? Settings = null);