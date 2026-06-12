using SemanticChain.Application.Exceptions;
using SemanticChain.Core.Abstractions;
using SemanticChain.Core.Models;
using SemanticChain.Infrastructure.Execution;
using SemanticChain.Infrastructure.Gates;
using Xunit;

namespace SemanticChain.Tests.Infrastructure;

public sealed class GateExecutorAndTopScoreGateTests
{
    [Fact]
    public async Task GateExecutor_DelegatesToMatchingGate()
    {
        var gate = new FakeGate("gate-1");
        var executor = new GateExecutor(new[] { gate });

        var result = await executor.EvaluateAsync(new GateContext("gate-1", "stage-1", Array.Empty<Candidate>()));

        Assert.True(gate.WasCalled);
        Assert.Equal("gate-1", result.GateId);
    }

    [Fact]
    public async Task GateExecutor_Throws_WhenGateIsNotRegistered()
    {
        var executor = new GateExecutor(new[] { new FakeGate("gate-1") });

        await Assert.ThrowsAsync<InvalidPipelineRequestException>(() => executor.EvaluateAsync(
            new GateContext("missing-gate", "stage-1", Array.Empty<Candidate>())));
    }

    [Fact]
    public async Task TopScoreGate_SelectsHighestScores_WithConfiguredCount()
    {
        var gate = new TopScoreGate("gate-1");
        var context = new GateContext(
            "gate-1",
            "stage-1",
            new[]
            {
                new Candidate("candidate-1", "stage-1", "agent-1", "a", 0.2),
                new Candidate("candidate-2", "stage-1", "agent-1", "b", 0.8),
                new Candidate("candidate-3", "stage-1", "agent-1", "c", 0.6)
            },
            new Dictionary<string, string> { ["selectCount"] = "2" });

        var result = await gate.EvaluateAsync(context);

        Assert.Equal(2, result.SelectedCandidates.Count);
        Assert.Equal("candidate-2", result.SelectedCandidates[0].Id);
        Assert.Equal("candidate-3", result.SelectedCandidates[1].Id);
        Assert.Equal(3, result.Decisions.Count);
    }

    private sealed class FakeGate : IGate
    {
        public FakeGate(string id)
        {
            Id = id;
        }

        public bool WasCalled { get; private set; }

        public string Id { get; }

        public string DisplayName => Id;

        public Task<GateExecutionResult> EvaluateAsync(GateContext context, CancellationToken cancellationToken = default)
        {
            WasCalled = true;
            return Task.FromResult(new GateExecutionResult(
                Id,
                Array.Empty<GateDecision>(),
                context.Candidates,
                DateTimeOffset.UtcNow));
        }
    }
}