using SemanticChain.Application.Models;
using SemanticChain.Application.Services;
using SemanticChain.Core.Models;
using Xunit;

namespace SemanticChain.Tests.Services;

public sealed class DefaultMetricsCollectorTests
{
    [Fact]
    public void Collect_ComputesBasicRunMetrics()
    {
        var collector = new DefaultMetricsCollector();
        var state = new PipelineExecutionState(
            "run-1",
            CreateProfile(),
            new ContextBundle(new OrchestrationTask("task-1", "Task 1")),
            new[]
            {
                new AgentExecutionResult(
                    "agent-1",
                    new[]
                    {
                        new Candidate("candidate-1", "stage-1", "agent-1", "alpha", 0.5, 1, new DateTimeOffset(2024, 01, 01, 10, 00, 00, TimeSpan.Zero)),
                        new Candidate("candidate-2", "stage-1", "agent-1", "beta", 0.7, 2, new DateTimeOffset(2024, 01, 01, 10, 00, 01, TimeSpan.Zero))
                    },
                    TimeSpan.FromSeconds(3),
                    new DateTimeOffset(2024, 01, 01, 10, 00, 02, TimeSpan.Zero)),
                new AgentExecutionResult(
                    "agent-2",
                    new[]
                    {
                        new Candidate("candidate-3", "stage-2", "agent-2", "alpha", 0.9, 1, new DateTimeOffset(2024, 01, 01, 10, 00, 03, TimeSpan.Zero))
                    },
                    TimeSpan.FromSeconds(2),
                    new DateTimeOffset(2024, 01, 01, 10, 00, 04, TimeSpan.Zero))
            },
            Array.Empty<GateExecutionResult>(),
            new[]
            {
                new Candidate("candidate-1", "stage-1", "agent-1", "alpha", 0.5, 1, new DateTimeOffset(2024, 01, 01, 10, 00, 00, TimeSpan.Zero)),
                new Candidate("candidate-2", "stage-1", "agent-1", "beta", 0.7, 2, new DateTimeOffset(2024, 01, 01, 10, 00, 01, TimeSpan.Zero))
            },
            new DateTimeOffset(2024, 01, 01, 10, 00, 00, TimeSpan.Zero),
            new DateTimeOffset(2024, 01, 01, 10, 00, 05, TimeSpan.Zero));

        var metrics = collector.Collect(state);

        Assert.Equal(3, metrics.CandidateCount);
        Assert.Equal(2, metrics.SelectedCount);
        Assert.Equal(2d / 3d, metrics.PassRate, 5);
        Assert.Equal(0.6, metrics.AverageScore, 5);
        Assert.Equal(1.0, metrics.DiversityScore, 5);
        Assert.Equal(TimeSpan.FromSeconds(5), metrics.TotalLatency);
    }

    private static Profile CreateProfile()
        => new(
            "profile-1",
            "Profile 1",
            null,
            SemanticChain.Core.Enums.DnaRequirement.Optional,
            new PipelineSpec("pipeline-1", "Pipeline 1", "1.0.0", "profile-1", Array.Empty<StageSpec>()),
            new[] { new AgentSpec("agent-1", "Agent 1") });
}