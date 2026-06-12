using SemanticChain.Application.Models;
using SemanticChain.Core.Models;

namespace SemanticChain.Application.Abstractions;

public interface IMetricsCollector
{
    MetricSet Collect(PipelineExecutionState state);
}