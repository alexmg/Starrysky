using Octokit;
using Octokit.Internal;
using Starrysky.Services;

namespace Starrysky.UnitTests;

public static class Fakes
{
    public static Repository CreateRepository(string name = "cool-lib", string owner = "dudes") =>
        CreateRepository(name, owner, $"{name} is a cool repo");

    public static Repository CreateRepository(string name, string owner, string? description) =>
        CreateRepository(123, name, owner, description);

    public static Repository CreateRepository(long id, string name, string owner, string? description = null) =>
        new SimpleJsonSerializer()
            .Deserialize<Repository>(
                //language=JSON
                $$"""
                  {
                    "id": {{id}},
                    "name": "{{name}}",
                    "description": {{(description is null ? "null" : $"\"{description}\"")}},
                    "html_url": "https://github.com/{{owner}}/{{name}}",
                    "owner": {
                      "login": "{{owner}}"
                    }
                  }
                  """);

    public static RepositoryStar CreateRepositoryStar(
        string name = "cool-lib",
        string owner = "dudes",
        DateTimeOffset? starredAt = null,
        long id = 123) =>
        new(
            starredAt ?? new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero),
            CreateRepository(id, name, owner, $"{name} is a cool repo"));

    public static User CreateUser(string login = "username") =>
        new SimpleJsonSerializer()
            .Deserialize<User>(
                //language=JSON
                $$"""
                  {
                    "login": "{{login}}"
                  }
                  """);

    internal static IGitRepository CreateGitRepository()
    {
        var gitRepository = Substitute.For<IGitRepository>();
        gitRepository.GetRepositoryRoot().Returns(Environment.CurrentDirectory);
        return gitRepository;
    }
}
