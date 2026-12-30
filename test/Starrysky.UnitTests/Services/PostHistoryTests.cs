using System.IO.Abstractions;
using System.Text.Json;
using Starrysky.Services;

namespace Starrysky.UnitTests.Services;

public class PostHistoryTests
{
    [Fact]
    public async Task GetPostedIds_WithoutHistory_ReturnsEmpty()
    {
        // Arrange
        var gitRepository = Fakes.CreateGitRepository();
        var fileSystem = Substitute.For<IFileSystem>();
        var history = new PostHistory(gitRepository, fileSystem);

        // Act
        var ids = await history.GetPostedIds();

        // Assert
        ids.ShouldBeEmpty();
    }

    [Fact]
    public async Task GetPostedIds_WithHistory_ReturnsIds()
    {
        // Arrange
        var gitRepository = Fakes.CreateGitRepository();
        long[] postIds = [1, 2, 3];
        var jsonl = string.Concat(postIds.Select(x => $"{JsonSerializer.Serialize(new { Id = x })}\n"));
        var historyFile = Substitute.For<IFile>();
        var path = Path.Combine(gitRepository.GetRepositoryRoot(), Constants.HistoryFileName);
        historyFile.Exists(path).Returns(true);
        historyFile.ReadAllTextAsync(path, Arg.Any<CancellationToken>()).Returns(Task.FromResult(jsonl));
        var fileSystem = Substitute.For<IFileSystem>();
        fileSystem.File.Returns(historyFile);
        var history = new PostHistory(gitRepository, fileSystem);

        // Act
        var ids = await history.GetPostedIds();

        // Assert
        ids.ShouldBe(postIds);
    }

    [Fact]
    public async Task GetPostedIds_WithBlankLinesAndCrLf_ReturnsIds()
    {
        // Arrange
        var gitRepository = Fakes.CreateGitRepository();
        var jsonl = "{\"Id\":1,\"Name\":\"a/b\",\"Timestamp\":\"2025-01-01T00:00:00+00:00\"}\r\n\r\n{\"Id\":2,\"Name\":\"c/d\",\"Timestamp\":\"2025-01-02T00:00:00+00:00\"}\r\n";
        var historyFile = Substitute.For<IFile>();
        var path = Path.Combine(gitRepository.GetRepositoryRoot(), Constants.HistoryFileName);
        historyFile.Exists(path).Returns(true);
        historyFile.ReadAllTextAsync(path, Arg.Any<CancellationToken>()).Returns(Task.FromResult(jsonl));
        var fileSystem = Substitute.For<IFileSystem>();
        fileSystem.File.Returns(historyFile);
        var history = new PostHistory(gitRepository, fileSystem);

        // Act
        var ids = await history.GetPostedIds();

        // Assert
        ids.ShouldBe([1, 2]);
    }

    [Fact]
    public async Task GetPostedIds_WithEmptyHistory_ReturnsEmpty()
    {
        // Arrange
        var gitRepository = Fakes.CreateGitRepository();
        var historyFile = Substitute.For<IFile>();
        var path = Path.Combine(gitRepository.GetRepositoryRoot(), Constants.HistoryFileName);
        historyFile.Exists(path).Returns(true);
        historyFile.ReadAllTextAsync(path, Arg.Any<CancellationToken>()).Returns(Task.FromResult(string.Empty));
        var fileSystem = Substitute.For<IFileSystem>();
        fileSystem.File.Returns(historyFile);
        var history = new PostHistory(gitRepository, fileSystem);

        // Act
        var ids = await history.GetPostedIds();

        // Assert
        ids.ShouldBeEmpty();
    }

    [Fact]
    public async Task GetPostedIds_WithLegacyHistory_ReturnsIdsWithoutMigrating()
    {
        // Arrange
        var gitRepository = Fakes.CreateGitRepository();
        long[] postIds = [1, 2, 3];
        var json = JsonSerializer.Serialize(postIds.Select(x => new { Id = x }).ToArray());
        var historyFile = Substitute.For<IFile>();
        var root = gitRepository.GetRepositoryRoot();
        var path = Path.Combine(root, Constants.HistoryFileName);
        var legacyPath = Path.Combine(root, Constants.LegacyHistoryFileName);
        historyFile.Exists(path).Returns(false);
        historyFile.Exists(legacyPath).Returns(true);
        historyFile.ReadAllTextAsync(legacyPath, Arg.Any<CancellationToken>()).Returns(Task.FromResult(json));
        var fileSystem = Substitute.For<IFileSystem>();
        fileSystem.File.Returns(historyFile);
        var history = new PostHistory(gitRepository, fileSystem);

        // Act
        var ids = await history.GetPostedIds();

        // Assert
        ids.ShouldBe(postIds);
        await historyFile.DidNotReceive().WriteAllTextAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
        historyFile.DidNotReceive().Delete(Arg.Any<string>());
    }

    [Fact]
    public async Task AddPosted_WithoutHistory_WritesSingleJsonlLine()
    {
        // Arrange
        var gitRepository = Fakes.CreateGitRepository();
        var historyFile = Substitute.For<IFile>();
        var root = gitRepository.GetRepositoryRoot();
        var path = Path.Combine(root, Constants.HistoryFileName);
        var legacyPath = Path.Combine(root, Constants.LegacyHistoryFileName);
        historyFile.Exists(path).Returns(false);
        historyFile.Exists(legacyPath).Returns(false);
        string? written = null;
        historyFile.WriteAllTextAsync(path, Arg.Do<string>(x => written = x), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        var fileSystem = Substitute.For<IFileSystem>();
        fileSystem.File.Returns(historyFile);
        var history = new PostHistory(gitRepository, fileSystem);
        var repository = Fakes.CreateRepository();

        // Act
        await history.AddPosted(repository);

        // Assert
        written.ShouldNotBeNull();
        written.EndsWith('\n').ShouldBeTrue();
        var lines = written.TrimEnd('\n').Split('\n');
        lines.Length.ShouldBe(1);
        using var doc = JsonDocument.Parse(lines[0]);
        doc.RootElement.GetProperty("Id").GetInt64().ShouldBe(repository.Id);
        doc.RootElement.GetProperty("Name").GetString().ShouldBe(repository.GetName());
        doc.RootElement.GetProperty("Timestamp").GetDateTimeOffset().ShouldNotBe(default);
    }

    [Fact]
    public async Task AddPosted_WithHistory_AppendsJsonlLine()
    {
        // Arrange
        var gitRepository = Fakes.CreateGitRepository();
        var historyFile = Substitute.For<IFile>();
        var path = Path.Combine(gitRepository.GetRepositoryRoot(), Constants.HistoryFileName);
        historyFile.Exists(path).Returns(true);
        historyFile.ReadAllTextAsync(path, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult("{\"Id\":1,\"Name\":\"a/b\",\"Timestamp\":\"2025-01-01T00:00:00+00:00\"}\n"));
        string? appended = null;
        historyFile.AppendAllTextAsync(path, Arg.Do<string>(x => appended = x), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        var fileSystem = Substitute.For<IFileSystem>();
        fileSystem.File.Returns(historyFile);
        var history = new PostHistory(gitRepository, fileSystem);
        var repository = Fakes.CreateRepository(42, "new-lib", "owner");

        // Act
        await history.AddPosted(repository);

        // Assert
        appended.ShouldNotBeNull();
        appended.StartsWith('\n').ShouldBeFalse();
        appended.EndsWith('\n').ShouldBeTrue();
        var lines = appended.TrimEnd('\n').Split('\n');
        lines.Length.ShouldBe(1);
        using var doc = JsonDocument.Parse(lines[0]);
        doc.RootElement.GetProperty("Id").GetInt64().ShouldBe(42);
        doc.RootElement.GetProperty("Name").GetString().ShouldBe("owner/new-lib");
    }

    [Fact]
    public async Task AddPosted_WithHistoryWithoutTrailingNewline_InsertsNewlineBeforeAppending()
    {
        // Arrange
        var gitRepository = Fakes.CreateGitRepository();
        var historyFile = Substitute.For<IFile>();
        var path = Path.Combine(gitRepository.GetRepositoryRoot(), Constants.HistoryFileName);
        historyFile.Exists(path).Returns(true);
        historyFile.ReadAllTextAsync(path, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult("{\"Id\":1,\"Name\":\"a/b\",\"Timestamp\":\"2025-01-01T00:00:00+00:00\"}"));
        string? appended = null;
        historyFile.AppendAllTextAsync(path, Arg.Do<string>(x => appended = x), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        var fileSystem = Substitute.For<IFileSystem>();
        fileSystem.File.Returns(historyFile);
        var history = new PostHistory(gitRepository, fileSystem);
        var repository = Fakes.CreateRepository(42, "new-lib", "owner");

        // Act
        await history.AddPosted(repository);

        // Assert
        appended.ShouldNotBeNull();
        appended.StartsWith('\n').ShouldBeTrue();
        appended.EndsWith('\n').ShouldBeTrue();
        using var doc = JsonDocument.Parse(appended.Trim());
        doc.RootElement.GetProperty("Id").GetInt64().ShouldBe(42);
        doc.RootElement.GetProperty("Name").GetString().ShouldBe("owner/new-lib");
    }

    [Fact]
    public async Task AddPosted_WithLegacyHistory_MigratesToJsonlAndDeletesLegacyFile()
    {
        // Arrange
        var gitRepository = Fakes.CreateGitRepository();
        var firstTimestamp = new DateTimeOffset(2024, 12, 11, 21, 46, 30, TimeSpan.FromHours(10));
        var secondTimestamp = new DateTimeOffset(2025, 1, 7, 0, 26, 57, TimeSpan.FromHours(10));
        var legacyJson = JsonSerializer.Serialize(new[]
        {
            new { Id = 1L, Name = "owner/first", Timestamp = firstTimestamp },
            new { Id = 2L, Name = "owner/second", Timestamp = secondTimestamp }
        });
        var historyFile = Substitute.For<IFile>();
        var root = gitRepository.GetRepositoryRoot();
        var path = Path.Combine(root, Constants.HistoryFileName);
        var legacyPath = Path.Combine(root, Constants.LegacyHistoryFileName);
        historyFile.Exists(path).Returns(false);
        historyFile.Exists(legacyPath).Returns(true);
        historyFile.ReadAllTextAsync(legacyPath, Arg.Any<CancellationToken>()).Returns(Task.FromResult(legacyJson));
        string? written = null;
        historyFile.WriteAllTextAsync(path, Arg.Do<string>(x => written = x), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        var fileSystem = Substitute.For<IFileSystem>();
        fileSystem.File.Returns(historyFile);
        var history = new PostHistory(gitRepository, fileSystem);
        var repository = Fakes.CreateRepository(3, "third", "owner");

        // Act
        await history.AddPosted(repository);

        // Assert
        written.ShouldNotBeNull();
        written.EndsWith('\n').ShouldBeTrue();
        var lines = written.TrimEnd('\n').Split('\n');
        lines.Length.ShouldBe(3);

        using var first = JsonDocument.Parse(lines[0]);
        first.RootElement.GetProperty("Id").GetInt64().ShouldBe(1);
        first.RootElement.GetProperty("Name").GetString().ShouldBe("owner/first");
        first.RootElement.GetProperty("Timestamp").GetDateTimeOffset().ShouldBe(firstTimestamp);

        using var second = JsonDocument.Parse(lines[1]);
        second.RootElement.GetProperty("Id").GetInt64().ShouldBe(2);
        second.RootElement.GetProperty("Name").GetString().ShouldBe("owner/second");
        second.RootElement.GetProperty("Timestamp").GetDateTimeOffset().ShouldBe(secondTimestamp);

        using var third = JsonDocument.Parse(lines[2]);
        third.RootElement.GetProperty("Id").GetInt64().ShouldBe(3);
        third.RootElement.GetProperty("Name").GetString().ShouldBe("owner/third");
        third.RootElement.GetProperty("Timestamp").GetDateTimeOffset().ShouldNotBe(default);

        historyFile.Received(1).Delete(legacyPath);
    }

    [Fact]
    public async Task AddPosted_WithEmptyLegacyHistory_MigratesToJsonlAndDeletesLegacyFile()
    {
        // Arrange
        var gitRepository = Fakes.CreateGitRepository();
        var historyFile = Substitute.For<IFile>();
        var root = gitRepository.GetRepositoryRoot();
        var path = Path.Combine(root, Constants.HistoryFileName);
        var legacyPath = Path.Combine(root, Constants.LegacyHistoryFileName);
        historyFile.Exists(path).Returns(false);
        historyFile.Exists(legacyPath).Returns(true);
        historyFile.ReadAllTextAsync(legacyPath, Arg.Any<CancellationToken>()).Returns(Task.FromResult(string.Empty));
        string? written = null;
        historyFile.WriteAllTextAsync(path, Arg.Do<string>(x => written = x), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        var fileSystem = Substitute.For<IFileSystem>();
        fileSystem.File.Returns(historyFile);
        var history = new PostHistory(gitRepository, fileSystem);
        var repository = Fakes.CreateRepository(3, "third", "owner");

        // Act
        await history.AddPosted(repository);

        // Assert
        written.ShouldNotBeNull();
        var lines = written.TrimEnd('\n').Split('\n');
        lines.Length.ShouldBe(1);
        using var doc = JsonDocument.Parse(lines[0]);
        doc.RootElement.GetProperty("Id").GetInt64().ShouldBe(3);
        historyFile.Received(1).Delete(legacyPath);
    }
}
