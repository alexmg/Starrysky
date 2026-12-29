using Octokit;

namespace Starrysky.Services;

internal interface IGitHubQuery
{
    Task<IReadOnlyList<RepositoryStar>> GetRepositories(CancellationToken cancellationToken);
}
