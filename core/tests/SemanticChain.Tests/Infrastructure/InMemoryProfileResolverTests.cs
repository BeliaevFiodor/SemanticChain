using SemanticChain.Application.Exceptions;
using SemanticChain.Core.Enums;
using SemanticChain.Core.Models;
using SemanticChain.Infrastructure.Profiles;
using Xunit;

namespace SemanticChain.Tests.Infrastructure;

public sealed class InMemoryProfileResolverTests
{
    [Fact]
    public async Task ResolveAsync_ReturnsProfile_WhenExists()
    {
        var profile = CreateProfile("profile-1");
        var resolver = new InMemoryProfileResolver(new[] { profile });

        var result = await resolver.ResolveAsync("profile-1");

        Assert.Equal(profile.Id, result.Id);
    }

    [Fact]
    public async Task ResolveAsync_Throws_WhenMissing()
    {
        var resolver = new InMemoryProfileResolver(new[] { CreateProfile("profile-1") });

        await Assert.ThrowsAsync<ProfileNotFoundException>(() => resolver.ResolveAsync("missing"));
    }

    [Fact]
    public async Task ListAsync_ReturnsAllProfilesOrderedById()
    {
        var resolver = new InMemoryProfileResolver(new[] { CreateProfile("b"), CreateProfile("a") });

        var profiles = await resolver.ListAsync();

        Assert.Equal(2, profiles.Count);
        Assert.Equal("a", profiles[0].Id);
        Assert.Equal("b", profiles[1].Id);
    }

    private static Profile CreateProfile(string id)
        => new(
            id,
            id,
            null,
            DnaRequirement.Optional,
            new PipelineSpec($"pipeline-{id}", "Pipeline", "1.0.0", id, new[]
            {
                new StageSpec("stage-1", "Stage 1", StageKind.Agent, AgentId: "agent-1", Order: 1)
            }),
            new[] { new AgentSpec("agent-1", "Agent 1") });
}