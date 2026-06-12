using SemanticChain.Core.Models;

namespace SemanticChain.Application.Models;

public sealed record PipelineRunRequest(
    string ProfileId,
    ContextBundle Context,
    IReadOnlyDictionary<string, string>? Overrides = null,
    AgentRuntimeOptions? RuntimeOptions = null,
    string? CorrelationId = null,
    string? IdempotencyKey = null);