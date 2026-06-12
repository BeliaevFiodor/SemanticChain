namespace SemanticChain.Management.Application.Models;

public sealed record DnaContextDto(
    string? Voice,
    string? Tone,
    string? Style,
    string? Genre,
    IReadOnlyDictionary<string, string>? Attributes = null,
    IReadOnlyList<string>? Constraints = null,
    IReadOnlyList<string>? References = null);
