using System.IO.Abstractions;
using System.Text.Json;
using JetBrains.Annotations;
using Octokit;

namespace Starrysky.Services;

internal sealed class PostHistory : IPostHistory
{
    private readonly IFileSystem _fileSystem;
    private readonly string _historyFilePath;
    private readonly string _legacyHistoryFilePath;

    public PostHistory(IGitRepository gitRepository, IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
        var root = gitRepository.GetRepositoryRoot();
        _historyFilePath = Path.Combine(root, Constants.HistoryFileName);
        _legacyHistoryFilePath = Path.Combine(root, Constants.LegacyHistoryFileName);
    }

    public async Task<HashSet<long>> GetPostedIds()
    {
        var history = await GetHistoryData();
        return history.Select(x => x.Id).ToHashSet();
    }

    public async Task AddPosted(Repository repository)
    {
        var entry = new HistoryEntry(repository.Id, repository.GetName(), DateTimeOffset.Now);

        if (_fileSystem.File.Exists(_historyFilePath))
        {
            var existing = await _fileSystem.File.ReadAllTextAsync(_historyFilePath);
            var prefix = existing.Length > 0 && !existing.EndsWith('\n') ? "\n" : string.Empty;
            await _fileSystem.File.AppendAllTextAsync(_historyFilePath, $"{prefix}{JsonSerializer.Serialize(entry)}\n");
            return;
        }

        if (_fileSystem.File.Exists(_legacyHistoryFilePath))
        {
            var history = await ReadLegacyHistory();
            history.Add(entry);
            var data = string.Concat(history.Select(x => $"{JsonSerializer.Serialize(x)}\n"));
            await _fileSystem.File.WriteAllTextAsync(_historyFilePath, data);
            _fileSystem.File.Delete(_legacyHistoryFilePath);
            return;
        }

        await _fileSystem.File.WriteAllTextAsync(_historyFilePath, $"{JsonSerializer.Serialize(entry)}\n");
    }

    private async Task<List<HistoryEntry>> GetHistoryData()
    {
        if (_fileSystem.File.Exists(_historyFilePath))
        {
            return await ReadJsonlHistory();
        }

        if (_fileSystem.File.Exists(_legacyHistoryFilePath))
        {
            return await ReadLegacyHistory();
        }

        return [];
    }

    private async Task<List<HistoryEntry>> ReadJsonlHistory()
    {
        var content = await _fileSystem.File.ReadAllTextAsync(_historyFilePath);
        var history = new List<HistoryEntry>();
        foreach (var line in content.AsSpan().EnumerateLines())
        {
            if (line.IsWhiteSpace())
            {
                continue;
            }

            var entry = JsonSerializer.Deserialize<HistoryEntry>(line);
            if (entry is not null)
            {
                history.Add(entry);
            }
        }

        return history;
    }

    private async Task<List<HistoryEntry>> ReadLegacyHistory()
    {
        var json = await _fileSystem.File.ReadAllTextAsync(_legacyHistoryFilePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        return JsonSerializer.Deserialize<List<HistoryEntry>>(json) ?? [];
    }

    private sealed record HistoryEntry(long Id, [UsedImplicitly] string Name, DateTimeOffset Timestamp);
}
