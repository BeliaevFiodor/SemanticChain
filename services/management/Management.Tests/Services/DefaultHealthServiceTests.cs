using SemanticChain.Management.Application.Services;

namespace SemanticChain.Management.Tests.Services;

public sealed class DefaultHealthServiceTests
{
    [Fact]
    public async Task GetStatusAsync_ReturnsHealthyStatus()
    {
        var service = new DefaultHealthService();

        var result = await service.GetStatusAsync();

        Assert.Equal("healthy", result.Status);
        Assert.True(result.CheckedAtUtc <= DateTimeOffset.UtcNow);
    }
}
