using Octokit;

namespace Starrysky.Services;

internal static class RepositorySelector
{
    internal const double HalfLifeDays = 180.0;

    public static RepositoryStar Select(IReadOnlyList<RepositoryStar> repositories, Random? random = null)
    {
        ArgumentOutOfRangeException.ThrowIfZero(repositories.Count);

        if (repositories.Count == 1)
        {
            return repositories[0];
        }

        var newest = repositories.Max(x => x.StarredAt);
        var weights = new double[repositories.Count];
        var totalWeight = 0.0;

        for (var i = 0; i < repositories.Count; i++)
        {
            var ageDays = Math.Max(0.0, (newest - repositories[i].StarredAt).TotalDays);
            var weight = Math.Pow(2.0, -ageDays / HalfLifeDays);
            weights[i] = weight;
            totalWeight += weight;
        }

        var target = (random ?? Random.Shared).NextDouble() * totalWeight;
        var cumulative = 0.0;
        var fallback = repositories[0];

        for (var i = 0; i < repositories.Count; i++)
        {
            if (weights[i] <= 0.0)
            {
                continue;
            }

            fallback = repositories[i];
            cumulative += weights[i];
            if (target < cumulative)
            {
                return repositories[i];
            }
        }

        return fallback;
    }
}
