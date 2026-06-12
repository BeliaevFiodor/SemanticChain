using SemanticChain.Application.Services;
using SemanticChain.Core.Enums;
using SemanticChain.Core.Models;
using Xunit;

namespace SemanticChain.Tests.Services;

public sealed class DefaultContextMergerTests
{
    [Fact]
    public void Merge_RespectsPrecedence_ProfileDefaultsThenContextThenOverrides()
    {
        var merger = new DefaultContextMerger();
        var profile = CreateProfile(defaults: new Dictionary<string, string>
        {
            ["a"] = "profile-a",
            ["b"] = "profile-b"
        });

        var context = new ContextBundle(
            CreateTask(),
            new DnaContext(Voice: "calm"),
            new Dictionary<string, string>
            {
                ["b"] = "context-b",
                ["c"] = "context-c"
            },
            new[] { "note-1" });

        var result = merger.Merge(profile, context, new Dictionary<string, string>
        {
            ["c"] = "override-c",
            ["d"] = "override-d"
        });

        Assert.Equal("profile-a", result.Variables!["a"]);
        Assert.Equal("context-b", result.Variables!["b"]);
        Assert.Equal("override-c", result.Variables!["c"]);
        Assert.Equal("override-d", result.Variables!["d"]);
        Assert.Equal(context.Task, result.Task);
        Assert.Equal(context.Dna, result.Dna);
        Assert.Single(result.Notes!);
    }

    private static Profile CreateProfile(IReadOnlyDictionary<string, string>? defaults = null)
        => new(
            "profile-1",
            "Profile 1",
            null,
            DnaRequirement.Optional,
            CreatePipeline(),
            new[] { CreateAgent() },
            defaults);

    private static PipelineSpec CreatePipeline()
        => new(
            "pipeline-1",
            "Pipeline 1",
            "1.0.0",
            "profile-1",
            new[] { CreateAgentStage() });

    private static StageSpec CreateAgentStage()
        => new("stage-1", "Stage 1", StageKind.Agent, AgentId: "agent-1", Order: 1);

    private static AgentSpec CreateAgent()
        => new("agent-1", "Agent 1");

    private static OrchestrationTask CreateTask()
        => new("task-1", "Task 1");
}