using Octokit;
using Starrysky.Services;

namespace Starrysky.UnitTests.Services;

public class GitHubQueryTests
{
    [Fact]
    public async Task GetRepositories_StarsAvailable_ReturnsStarredRepositories()
    {
        // Arrange
        var client = Substitute.For<IGitHubClient>();
        IReadOnlyList<RepositoryStar> expected = [Fakes.CreateRepositoryStar()];
        client.Activity.Starring.GetAllForCurrentWithTimestamps(Arg.Any<ApiOptions>())
            .Returns(Task.FromResult(expected));

        var factory = Substitute.For<IGitHubClientFactory>();
        factory.GetClient().Returns(client);

        var gitHubQuery = new GitHubQuery(factory);

        // Act
        var repositories = await gitHubQuery.GetRepositories(CancellationToken.None);

        // Assert
        repositories.ShouldBeEquivalentTo(expected);
    }
}
