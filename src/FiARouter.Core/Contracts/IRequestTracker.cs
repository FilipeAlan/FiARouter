using FiARouter.Core.Models;

namespace FiARouter.Core.Contracts;

/// <summary>Records request metrics for observability and cost tracking.</summary>
public interface IRequestTracker
{
    Task RecordAsync(RequestRecord record, CancellationToken cancellationToken = default);
    IReadOnlyList<RequestRecord> GetRecent(int count = 100);
}
