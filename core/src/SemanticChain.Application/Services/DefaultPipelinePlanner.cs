using SemanticChain.Application.Abstractions;
using SemanticChain.Application.Exceptions;
using SemanticChain.Application.Models;
using SemanticChain.Core.Enums;
using SemanticChain.Core.Models;

namespace SemanticChain.Application.Services;

public sealed class DefaultPipelinePlanner : IPipelinePlanner
{
    public PipelineResolution Resolve(Profile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);

        if (!string.Equals(profile.Id, profile.Pipeline.ProfileId, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidPipelineRequestException(
                $"Profile '{profile.Id}' does not match pipeline profile '{profile.Pipeline.ProfileId}'.");
        }

        var orderedStages = profile.Pipeline.Stages
            .Where(stage => stage.Enabled)
            .OrderBy(stage => stage.Order)
            .ThenBy(stage => stage.Id, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        ValidateStages(orderedStages);

        return new PipelineResolution(profile, profile.Pipeline, orderedStages);
    }

    private static void ValidateStages(IReadOnlyList<StageSpec> stages)
    {
        if (stages.Count == 0)
        {
            throw new InvalidPipelineRequestException("Pipeline must contain at least one enabled stage.");
        }

        foreach (var stage in stages)
        {
            if (stage.Kind == StageKind.Agent && string.IsNullOrWhiteSpace(stage.AgentId))
            {
                throw new InvalidPipelineRequestException($"Agent stage '{stage.Id}' must define AgentId.");
            }

            if (stage.Kind == StageKind.Gate && string.IsNullOrWhiteSpace(stage.GateId))
            {
                throw new InvalidPipelineRequestException($"Gate stage '{stage.Id}' must define GateId.");
            }
        }
    }
}