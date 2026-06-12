using SemanticChain.Application.Exceptions;
using SemanticChain.Core.Abstractions;
using SemanticChain.Core.Models;
using SemanticChain.Infrastructure.Execution;
using Xunit;

namespace SemanticChain.Tests.Infrastructure;

public sealed class AgentExecutorTests
{
    [Fact]
    public async Task ExecuteAsync_DelegatesToMatchingAgent()
    {
        var implementation = new FakeAgent("agent-1");
        var executor = new AgentExecutor(new[] { implementation });

        var result = await executor.ExecuteAsync(
            new AgentSpec("agent-1", "Agent 1"),
            new ContextBundle(new OrchestrationTask("task-1", "Task 1")),
            new AgentRuntimeOptions(Model: "gpt"));

        Assert.Equal("agent-1", result.AgentId);
        Assert.True(implementation.WasCalled);
        Assert.Single(result.Candidates);
    }

    [Fact]
    public async Task ExecuteAsync_Throws_WhenAgentIsNotRegistered()
    {
        var executor = new AgentExecutor(new[] { new FakeAgent("agent-1") });

        await Assert.ThrowsAsync<InvalidPipelineRequestException>(() => executor.ExecuteAsync(
            new AgentSpec("agent-404", "Agent Missing"),
            new ContextBundle(new OrchestrationTask("task-1", "Task 1")),
            new AgentRuntimeOptions()));
    }

    private sealed class FakeAgent : IAgent
    {
        public FakeAgent(string id)
        {
            Id = id;
        }

        public bool WasCalled { get; private set; }

        public string Id { get; }

        public string DisplayName => Id;

        public Task<AgentExecutionResult> ExecuteAsync(ContextBundle context, AgentRuntimeOptions options, CancellationToken cancellationToken = default)
        {
            WasCalled = true;
            return Task.FromResult(new AgentExecutionResult(
                Id,
                new[] { new Candidate("candidate-1", string.Empty, Id, "content", 0.8, 1, DateTimeOffset.UtcNow) },
                TimeSpan.Zero,
                DateTimeOffset.UtcNow));
        }
    }
}