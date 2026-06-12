using SemanticChain.Management.Application.Services;

namespace SemanticChain.Management.Tests.Services;

public sealed class DefaultFeaturesServiceTests
{
    [Fact]
    public async Task ListAsync_ReturnsExpectedFeatures()
    {
        var service = new DefaultFeaturesService();

        var result = await service.ListAsync();

        var names = result.Select(x => x.Name).ToArray();

        Assert.Equal(["profiles", "dna", "pipelines", "experiments"], names);
    }
}
