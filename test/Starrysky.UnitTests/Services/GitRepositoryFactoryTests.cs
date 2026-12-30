using Starrysky.Services;

namespace Starrysky.UnitTests.Services;

public class GitRepositoryFactoryTests
{
    [Fact]
    public void GetRepository_ReturnsInstance()
    {
        // Arrange
        var factory = new GitRepositoryFactory();
        var repositoryRoot = GitRepository.FindRepositoryRoot();

        // Act
        var repository = factory.GetRepository(repositoryRoot);

        // Assert
        Path.TrimEndingDirectorySeparator(repository.Info.WorkingDirectory)
            .ShouldBe(Path.TrimEndingDirectorySeparator(repositoryRoot));
    }
}
