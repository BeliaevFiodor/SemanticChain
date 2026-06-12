using SemanticChain.Core.Models;

namespace SemanticChain.Application.Models;

public sealed record PipelineExecutionRequest(
    Profile Profile,
    ContextBundle Context,
    PipelineResolution Resolution,
    AgentRuntimeOptions? RuntimeOptions = null,
    string? CorrelationId = null);