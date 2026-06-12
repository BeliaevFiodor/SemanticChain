using SemanticChain.Application.Abstractions;
using SemanticChain.Application.Exceptions;
using SemanticChain.Application.Models;
using SemanticChain.Application.Services;
using SemanticChain.Core.Enums;
using SemanticChain.Core.Models;
using Xunit;

namespace SemanticChain.Tests.Services;

public sealed class DefaultWorkflowOrchestratorTests
{
    [Fact]
    public async Task ExecuteAsync_ResolvesProfile_MergesContext_AndDelegatesToRunner()
    {
        var profile = CreateProfile();
        var resolver = new FakeProfileResolver(profile);
        var merger = new DefaultContextMerger();
        var planner = new DefaultPipelinePlanner();
        var runner = new FakePipelineRunner();
        var orchestrator = new DefaultWorkflowOrchestrator(resolver, merger, planner, runner);
        var request = new PipelineRunRequest(
            profile.Id,
            new ContextBundle(
                new OrchestrationTask("task-1", "Task 1"),
                new DnaContext(Voice: "calm"),
                new Dictionary<string, string> { ["input"] = "value" }),
            new Dictionary<string, string> { ["override"] = "1" });

        var result = await orchestrator.ExecuteAsync(request);

        Assert.Equal(profile.Id, result.Profile.Id);
        Assert.Equal("value", result.Snapshot.Context.Variables!["input"]);
        Assert.Equal("1", result.Snapshot.Context.Variables!["override"]);
        Assert.Equal(profile.Id, runner.CapturedRequest!.Profile.Id);
        Assert.Equal(profile.Pipeline.Id, runner.CapturedRequest.Resolution.Pipeline.Id);
        Assert.True(resolver.WasCalled);
    }

    [Fact]
    public async Task ExecuteAsync_Throws_WhenDNAIsRequiredAndMissing()
    {
        var profile = CreateProfile(dnaRequirement: DnaRequirement.Required);
        var resolver = new FakeProfileResolver(profile);
        var orchestrator = new DefaultWorkflowOrchestrator(
            resolver,
            new DefaultContextMerger(),
            new DefaultPipelinePlanner(),
            new FakePipelineRunner());

        var request = new PipelineRunRequest(profile.Id, new ContextBundle(new OrchestrationTask("task-1", "Task 1")));

        var exception = await Assert.ThrowsAsync<InvalidPipelineRequestException>(() => orchestrator.ExecuteAsync(request));

        Assert.Contains("requires DNA context", exception.Message);
    }

    [Fact]
    public async Task ExecuteAsync_UsesAgentCandidates_WhenNoGateResultsExist()
    {
        var profile = CreateProfile();
        var resolver = new FakeProfileResolver(profile);
        var runner = new FakePipelineRunner(includeGateSelection: false);
        var orchestrator = new DefaultWorkflowOrchestrator(
            resolver,
            new DefaultContextMerger(),
            new DefaultPipelinePlanner(),
            runner);

        var result = await orchestrator.ExecuteAsync(
            new PipelineRunRequest(profile.Id, new ContextBundle(new OrchestrationTask("task-1", "Task 1"), new DnaContext())));

        Assert.Single(result.SelectedCandidates);
        Assert.Equal("candidate-agent", result.SelectedCandidates[0].Id);
    }

    private static Profile CreateProfile(DnaRequirement dnaRequirement = DnaRequirement.Optional)
        => new(
            "profile-1",
            "Profile 1",
            null,
            dnaRequirement,
            new PipelineSpec(
                "pipeline-1",
                "Pipeline 1",
                "1.0.0",
                "profile-1",
                new[]
                {
                    new StageSpec("stage-1", "Stage 1", StageKind.Agent, AgentId: "agent-1", Order: 1)
                }),
            new[] { new AgentSpec("agent-1", "Agent 1") },
            new Dictionary<string, string> { ["default"] = "true" });

    private sealed class FakeProfileResolver : IProfileResolver
    {
        private readonly Profile _profile;

        public FakeProfileResolver(Profile profile)
        {
            _profile = profile;
        }

        public bool WasCalled { get; private set; }

        public Task<Profile> ResolveAsync(string profileId, CancellationToken cancellationToken = default)
        {
            WasCalled = true;
            return Task.FromResult(_profile);
        }

        public Task<IReadOnlyList<Profile>> ListAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<Profile>>(new[] { _profile });
    }

    private sealed class FakePipelineRunner : IPipelineRunner
    {
        private readonly bool _includeGateSelection;

        public FakePipelineRunner(bool includeGateSelection = true)
        {
            _includeGateSelection = includeGateSelection;
        }

        public PipelineExecutionRequest? CapturedRequest { get; private set; }

        public Task<RunSnapshot> RunAsync(PipelineExecutionRequest request, CancellationToken cancellationToken = default)
        {
            CapturedRequest = request;

            var state = new PipelineExecutionState(
                "run-1",
                request.Profile,
                request.Context,
                new[]
                {
                    new AgentExecutionResult(
                        "agent-1",
                        new[] { new Candidate("candidate-agent", "stage-1", "agent-1", "agent-content", 0.7, 1, DateTimeOffset.UtcNow) },
                        TimeSpan.Zero,
                        DateTimeOffset.UtcNow)
                },
                _includeGateSelection
                    ? new[]
                    {
                        new GateExecutionResult(
                            "gate-1",
                            Array.Empty<GateDecision>(),
                            new[] { new Candidate("candidate-gate", "stage-2", "agent-1", "gate-content", 0.9, 1, DateTimeOffset.UtcNow) },
                            DateTimeOffset.UtcNow)
                    }
                    : Array.Empty<GateExecutionResult>(),
                _includeGateSelection
                    ? new[] { new Candidate("candidate-gate", "stage-2", "agent-1", "gate-content", 0.9, 1, DateTimeOffset.UtcNow) }
                    : new[] { new Candidate("candidate-agent", "stage-1", "agent-1", "agent-content", 0.7, 1, DateTimeOffset.UtcNow) },
                DateTimeOffset.UtcNow,
                DateTimeOffset.UtcNow);

            return Task.FromResult(new RunSnapshot(
                state.RunId,
                state.Profile.Pipeline.Id,
                state.Profile.Id,
                state.Context,
                state.AgentRuns,
                state.GateRuns,
                new MetricSet(0, 0, 0, 0, 0, TimeSpan.Zero, 0m),
                "hash",
                state.StartedAtUtc,
                state.CompletedAtUtc));
        }
    }
}