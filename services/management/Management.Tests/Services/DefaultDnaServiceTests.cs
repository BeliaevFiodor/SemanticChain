using SemanticChain.Management.Application.Services;

namespace SemanticChain.Management.Tests.Services;

public sealed class DefaultDnaServiceTests
{
    [Fact]
    public async Task GetForUserAsync_ReturnsDeterministicDefaults()
    {
        var service = new DefaultDnaService();

        var result = await service.GetForUserAsync("user-1");

        Assert.Equal("neutral", result.Voice);
        Assert.Equal("balanced", result.Tone);
        Assert.Equal("concise", result.Style);
        Assert.Equal("general", result.Genre);
        Assert.NotNull(result.Attributes);
        Assert.Equal("user-1", result.Attributes!["userId"]);
        Assert.Equal("in-memory", result.Attributes["source"]);
    }

    [Fact]
    public async Task GetForUserAsync_ThrowsForEmptyUserId()
    {
        var service = new DefaultDnaService();

        await Assert.ThrowsAsync<ArgumentException>(() => service.GetForUserAsync(string.Empty));
    }
}
