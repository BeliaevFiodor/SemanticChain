using SemanticChain.Application.Models;
using SemanticChain.Core.Models;

namespace SemanticChain.Application.Abstractions;

public interface IRunSnapshotFactory
{
    RunSnapshot Create(PipelineExecutionState state, string configHash, IReadOnlyDictionary<string, string>? metadata = null);
}