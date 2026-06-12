using SemanticChain.Application.Exceptions;
using SemanticChain.Application.Services;
using SemanticChain.Core.Enums;
using SemanticChain.Core.Models;
using Xunit;

namespace SemanticChain.Tests.Services;

public sealed class DefaultPipelinePlannerTests
{
    [Fact]
    public void Resolve_ReturnsEnabledStagesOrderedByOrderThenId()
    {
        var planner = new DefaultPipelinePlanner();
        var profile = CreateProfile(new[]
        {
            new StageSpec("stage-b", "B", StageKind.Agent, AgentId: "agent-1", Order: 2),
            new StageSpec("stage-a", "A", StageKind.Agent, AgentId: "agent-1", Order: 1),
            new StageSpec("stage-disabled", "Disabled", StageKind.Gate, GateId: "gate-1", Enabled: false, Order: 0)
        });

        var resolution = planner.Resolve(profile);

        Assert.Equal(2, resolution.OrderedStages.Count);
        Assert.Equal("stage-a", resolution.OrderedStages[0].Id);
        Assert.Equal("stage-b", resolution.OrderedStages[1].Id);
    }

    [Fact]
    public void Resolve_Throws_WhenProfileAndPipelineIdsDiffer()
    {
        var planner = new DefaultPipelinePlanner();
        var profile = CreateProfile(new[]
        {
            new StageSpec("stage-1", "Stage 1", StageKind.Agent, AgentId: "agent-1", Order: 1)
        }, profileId: "profile-x", pipelineProfileId: "profile-y");

        var exception = Assert.Throws<InvalidPipelineRequestException>(() => planner.Resolve(profile));

        Assert.Contains("does not match pipeline profile", exception.Message);
    }

    [Fact]
    public void Resolve_Throws_WhenAgentStageHasNoAgentId()
    {
        var planner = new DefaultPipelinePlanner();
        var profile = CreateProfile(new[]
        {
            new StageSpec("stage-1", "Stage 1", StageKind.Agent, Order: 1)
        });

        var exception = Assert.Throws<InvalidPipelineRequestException>(() => planner.Resolve(profile));

        Assert.Contains("must define AgentId", exception.Message);
    }

    [Fact]
    public void Resolve_Throws_WhenGateStageHasNoGateId()
    {
        var planner = new DefaultPipelinePlanner();
        var profile = CreateProfile(new[]
        {
            new StageSpec("stage-1", "Stage 1", StageKind.Gate, Order: 1)
        });

        var exception = Assert.Throws<InvalidPipelineRequestException>(() => planner.Resolve(profile));

        Assert.Contains("must define GateId", exception.Message);
    }

    private static Profile CreateProfile(IReadOnlyList<StageSpec> stages, string profileId = "profile-1", string? pipelineProfileId = null)
        => new(
            profileId,
            "Profile 1",
            null,
            DnaRequirement.Optional,
            new PipelineSpec("pipeline-1", "Pipeline 1", "1.0.0", pipelineProfileId ?? profileId, stages),
            new[] { new AgentSpec("agent-1", "Agent 1") });
}