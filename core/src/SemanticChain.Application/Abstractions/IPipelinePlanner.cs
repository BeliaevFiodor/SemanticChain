using SemanticChain.Application.Models;
using SemanticChain.Core.Models;

namespace SemanticChain.Application.Abstractions;

public interface IPipelinePlanner
{
    PipelineResolution Resolve(Profile profile);
}