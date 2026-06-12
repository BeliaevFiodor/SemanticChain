namespace SemanticChain.Core.Models;

public sealed record DnaContext(
    string? Voice = null,
    string? Tone = null,
    string? Style = null,
    string? Genre = null,
    IReadOnlyList<string>? Constraints = null,
    IReadOnlyList<string>? References = null,
    IReadOnlyDictionary<string, string>? Attributes = null);