using Octokit;
using Starrysky.Services;

namespace Starrysky.UnitTests.Services;

public class RepositorySelectorTests
{
    private static readonly DateTimeOffset ReferenceDate = new(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Select_EmptyList_ThrowsArgumentOutOfRangeException()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => RepositorySelector.Select([]));
    }

    [Fact]
    public void Select_SingleRepository_ReturnsIt()
    {
        var star = Fakes.CreateRepositoryStar("only", starredAt: ReferenceDate, id: 1);

        var selected = RepositorySelector.Select([star]);

        selected.ShouldBe(star);
    }

    [Fact]
    public void Select_EqualTimestamps_WeightsUniformlyIncludingLast()
    {
        IReadOnlyList<RepositoryStar> stars =
        [
            Fakes.CreateRepositoryStar("first", starredAt: ReferenceDate, id: 1),
            Fakes.CreateRepositoryStar("second", starredAt: ReferenceDate, id: 2),
            Fakes.CreateRepositoryStar("third", starredAt: ReferenceDate, id: 3)
        ];

        RepositorySelector.Select(stars, new FixedRandom(0.0)).Repo.Name.ShouldBe("first");
        RepositorySelector.Select(stars, new FixedRandom(0.5)).Repo.Name.ShouldBe("second");
        RepositorySelector.Select(stars, new FixedRandom(0.99)).Repo.Name.ShouldBe("third");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Select_OneHalfLifeApart_UsesTwoToOneWeightRatio(bool oldestFirst)
    {
        var newest = Fakes.CreateRepositoryStar("newest", starredAt: ReferenceDate, id: 1);
        var older = Fakes.CreateRepositoryStar(
            "older",
            starredAt: ReferenceDate.AddDays(-RepositorySelector.HalfLifeDays),
            id: 2);
        IReadOnlyList<RepositoryStar> stars = oldestFirst ? [older, newest] : [newest, older];

        // Older weight = 0.5, newest weight = 1.0, total = 1.5
        if (oldestFirst)
        {
            RepositorySelector.Select(stars, new FixedRandom(0.32)).Repo.Name.ShouldBe("older");
            RepositorySelector.Select(stars, new FixedRandom(0.35)).Repo.Name.ShouldBe("newest");
        }
        else
        {
            RepositorySelector.Select(stars, new FixedRandom(0.65)).Repo.Name.ShouldBe("newest");
            RepositorySelector.Select(stars, new FixedRandom(0.68)).Repo.Name.ShouldBe("older");
        }
    }

    [Fact]
    public void Select_MuchNewerStar_SelectedMuchMoreOftenThanOlderStar()
    {
        var newest = Fakes.CreateRepositoryStar("newest", starredAt: ReferenceDate, id: 1);
        var old = Fakes.CreateRepositoryStar("old", starredAt: ReferenceDate.AddDays(-720), id: 2);
        IReadOnlyList<RepositoryStar> stars = [old, newest];
        var random = new Random(42);

        const int iterations = 10_000;
        var newestCount = 0;

        for (var i = 0; i < iterations; i++)
        {
            if (RepositorySelector.Select(stars, random).Repo.Id == newest.Repo.Id)
            {
                newestCount++;
            }
        }

        // 720 days = 4 half-lives => weight ratio 16:1 => ~94.1% newest
        newestCount.ShouldBeGreaterThan((int)(iterations * 0.9));
        newestCount.ShouldBeLessThan(iterations);
    }

    [Fact]
    public void Select_UnderflowedOldWeight_NeverSelectedEvenAtZeroSample()
    {
        var ancient = Fakes.CreateRepositoryStar("ancient", starredAt: DateTimeOffset.MinValue, id: 1);
        var newest = Fakes.CreateRepositoryStar("newest", starredAt: ReferenceDate, id: 2);
        IReadOnlyList<RepositoryStar> stars = [ancient, newest];

        var selected = RepositorySelector.Select(stars, new FixedRandom(0.0));

        selected.ShouldBe(newest);
    }

    private sealed class FixedRandom(double value) : Random
    {
        public override double NextDouble() => value;
    }
}
