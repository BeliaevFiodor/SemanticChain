using SemanticChain.Application.Abstractions;
using SemanticChain.Application.Models;
using SemanticChain.Application.Services;
using SemanticChain.Core.Enums;
using SemanticChain.Core.Models;
using Xunit;

namespace SemanticChain.Tests.Services;

public sealed class DefaultPipelineRunnerTests
{
    [Fact]
    public async Task RunAsync_ExecutesAgents_ThenAppliesGateSelection()
    {
        var profile = CreateProfile();
        var agentExecutor = new FakeAgentExecutor();
        var gateExecutor = new FakeGateExecutor();
        var snapshotFactory = new FakeRunSnapshotFactory();
        var runner = new DefaultPipelineRunner(agentExecutor, gateExecutor, snapshotFactory);
        var request = new PipelineExecutionRequest(
            profile,
            new ContextBundle(new OrchestrationTask("task-1", "Task 1")),
            new PipelineResolution(profile, profile.Pipeline, profile.Pipeline.Stages));

        var snapshot = await runner.RunAsync(request);

        Assert.Single(agentExecutor.Calls);
        Assert.Single(gateExecutor.Calls);
        Assert.Equal("candidate-2", snapshot.GateRuns.Single().SelectedCandidates.Single().Id);
        Assert.NotEmpty(snapshot.ConfigHash);
        Assert.Matches("^[a-f0-9]{64}$", snapshot.ConfigHash);
        Assert.Equal(snapshot.Context.Task.Id, request.Context.Task.Id);
    }

    [Fact]
    public async Task RunAsync_GeneratesStableHash_ForSameConfiguration()
    {
        var profile = CreateProfile();
        var runner = new DefaultPipelineRunner(new FakeAgentExecutor(), new FakeGateExecutor(), new FakeRunSnapshotFactory());
        var request = new PipelineExecutionRequest(
            profile,
            new ContextBundle(
                new OrchestrationTask("task-1", "Task 1", "desc"),
                new DnaContext(Tone: "calm"),
                new Dictionary<string, string> { ["x"] = "1" }),
            new PipelineResolution(profile, profile.Pipeline, profile.Pipeline.Stages),
            new AgentRuntimeOptions("model-a", 0.7, 512));

        var first = await runner.RunAsync(request);
        var second = await runner.RunAsync(request);

        Assert.Equal(first.ConfigHash, second.ConfigHash);
    }

    [Fact]
    public async Task RunAsync_ChangesHash_WhenRuntimeOptionsChange()
    {
        var profile = CreateProfile();
        var runner = new DefaultPipelineRunner(new FakeAgentExecutor(), new FakeGateExecutor(), new FakeRunSnapshotFactory());

        var requestA = new PipelineExecutionRequest(
            profile,
            new ContextBundle(new OrchestrationTask("task-1", "Task 1"), new DnaContext(Tone: "calm")),
            new PipelineResolution(profile, profile.Pipeline, profile.Pipeline.Stages),
            new AgentRuntimeOptions("model-a", 0.4, 512));

        var requestB = requestA with { RuntimeOptions = new AgentRuntimeOptions("model-a", 0.9, 512) };

        var snapshotA = await runner.RunAsync(requestA);
        var snapshotB = await runner.RunAsync(requestB);

        Assert.NotEqual(snapshotA.ConfigHash, snapshotB.ConfigHash);
    }

    [Fact]
    public async Task RunAsync_ChangesHash_WhenPipelineSettingsChange()
    {
        var profileA = CreateProfile(new Dictionary<string, string> { ["mode"] = "strict" });
        var profileB = CreateProfile(new Dictionary<string, string> { ["mode"] = "relaxed" });
        var runner = new DefaultPipelineRunner(new FakeAgentExecutor(), new FakeGateExecutor(), new FakeRunSnapshotFactory());

        var requestA = new PipelineExecutionRequest(
            profileA,
            new ContextBundle(new OrchestrationTask("task-1", "Task 1")),
            new PipelineResolution(profileA, profileA.Pipeline, profileA.Pipeline.Stages));

        var requestB = new PipelineExecutionRequest(
            profileB,
            new ContextBundle(new OrchestrationTask("task-1", "Task 1")),
            new PipelineResolution(profileB, profileB.Pipeline, profileB.Pipeline.Stages));

        var snapshotA = await runner.RunAsync(requestA);
        var snapshotB = await runner.RunAsync(requestB);

        Assert.NotEqual(snapshotA.ConfigHash, snapshotB.ConfigHash);
    }

    private static Profile CreateProfile(IReadOnlyDictionary<string, string>? pipelineSettings = null)
        => new(
            "profile-1",
            "Profile 1",
            null,
            DnaRequirement.Optional,
            new PipelineSpec(
                "pipeline-1",
                "Pipeline 1",
                "1.0.0",
                "profile-1",
                new[]
                {
                    new StageSpec("stage-1", "Stage 1", StageKind.Agent, AgentId: "agent-1", Order: 1),
                    new StageSpec("stage-2", "Stage 2", StageKind.Gate, GateId: "gate-1", Order: 2)
                },
                pipelineSettings),
            new[] { new AgentSpec("agent-1", "Agent 1") });

    private sealed class FakeAgentExecutor : IAgentExecutor
    {
        public List<(AgentSpec Agent, ContextBundle Context, AgentRuntimeOptions Options)> Calls { get; } = new();

        public Task<AgentExecutionResult> ExecuteAsync(AgentSpec agent, ContextBundle context, AgentRuntimeOptions options, CancellationToken cancellationToken = default)
        {
            Calls.Add((agent, context, options));

            return Task.FromResult(new AgentExecutionResult(
                agent.Id,
                new[]
                {
                    new Candidate("candidate-1", "", "", "keep-me", 0.2, 1),
                    new Candidate("candidate-2", "", "", "choose-me", 0.9, 2)
                },
                TimeSpan.FromSeconds(1),
                new DateTimeOffset(2024, 01, 01, 10, 00, 00, TimeSpan.Zero)));
        }
    }

    private sealed class FakeGateExecutor : IGateExecutor
    {
        public List<GateContext> Calls { get; } = new();

        public Task<GateExecutionResult> EvaluateAsync(GateContext context, CancellationToken cancellationToken = default)
        {
            Calls.Add(context);

            var selected = context.Candidates.Where(candidate => candidate.Id == "candidate-2").ToArray();
            var decisions = context.Candidates.Select(candidate => new GateDecision(candidate.Id, candidate.Id == "candidate-2", candidate.Score, candidate.Id == "candidate-2" ? null : "rejected", candidate.Id == "candidate-2" ? 1 : (int?)null)).ToArray();

            return Task.FromResult(new GateExecutionResult(
                context.GateId,
                decisions,
                selected,
                new DateTimeOffset(2024, 01, 01, 10, 00, 01, TimeSpan.Zero)));
        }
    }

    private sealed class FakeRunSnapshotFactory : IRunSnapshotFactory
    {
        public RunSnapshot Create(PipelineExecutionState state, string configHash, IReadOnlyDictionary<string, string>? metadata = null)
            => new(
                state.RunId,
                state.Profile.Pipeline.Id,
                state.Profile.Id,
                state.Context,
                state.AgentRuns,
                state.GateRuns,
                new MetricSet(state.AgentRuns.Sum(run => run.Candidates.Count), state.SelectedCandidates.Count, 0.5, 0.9, 1.0, TimeSpan.FromSeconds(1), 0m),
                configHash,
                state.StartedAtUtc,
                state.CompletedAtUtc,
                metadata);
    }
}