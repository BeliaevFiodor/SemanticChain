namespace SemanticChain.Core.Models;

public sealed record ContextBundle(
    OrchestrationTask Task,
    DnaContext? Dna = null,
    IReadOnlyDictionary<string, string>? Variables = null,
    IReadOnlyList<string>? Notes = null);