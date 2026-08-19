using System.Collections.Concurrent;
using FiARouter.Core.Contracts;
using FiARouter.Core.Models;

namespace FiARouter.Api;

/// <summary>Simple in-memory request tracker. Replace with a persistent store as needed.</summary>
public sealed class InMemoryRequestTracker : IRequestTracker
{
    private const int MaxRecords = 10_000;
    private readonly ConcurrentQueue<RequestRecord> _records = new();

    public Task RecordAsync(RequestRecord record, CancellationToken cancellationToken = default)
    {
        _records.Enqueue(record);
        while (_records.Count > MaxRecords)
            _records.TryDequeue(out _);

        return Task.CompletedTask;
    }

    public IReadOnlyList<RequestRecord> GetRecent(int count = 100)
        => _records.TakeLast(count).ToList();
}
