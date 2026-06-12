using SemanticChain.Data.Abstractions;
using SemanticChain.Data.Model;
using SemanticChain.Management.Application.Services;

namespace SemanticChain.Management.Tests.Services;

public sealed class DefaultProjectServiceTests
{
    [Fact]
    public async Task GetByUserAsync_MapsProjectsFromRepository()
    {
        var now = DateTimeOffset.UtcNow;
        var repository = new FakeProjectRepository(
        [
            new Project { Id = Guid.NewGuid(), UserId = "user-1", Name = "Alpha", CreatedAtUtc = now }
        ]);

        var service = new DefaultProjectService(repository);

        var result = await service.GetByUserAsync("user-1");

        Assert.Single(result);
        Assert.Equal("Alpha", result[0].Name);
        Assert.Equal("user-1", result[0].UserId);
    }

    [Fact]
    public async Task GetByUserAsync_ThrowsForEmptyUserId()
    {
        var service = new DefaultProjectService(new FakeProjectRepository([]));

        await Assert.ThrowsAsync<ArgumentException>(() => service.GetByUserAsync(""));
    }

    private sealed class FakeProjectRepository : IProjectRepository
    {
        private readonly IReadOnlyList<Project> _projects;

        public FakeProjectRepository(IReadOnlyList<Project> projects)
        {
            _projects = projects;
        }

        public Task<Project?> GetByIdAsync(Guid projectId, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_projects.FirstOrDefault(x => x.Id == projectId));
        }

        public Task<IReadOnlyList<Project>> GetByUserAsync(string userId, CancellationToken cancellationToken = default)
        {
            IReadOnlyList<Project> result = _projects.Where(x => x.UserId == userId).ToList();
            return Task.FromResult(result);
        }
    }
}
