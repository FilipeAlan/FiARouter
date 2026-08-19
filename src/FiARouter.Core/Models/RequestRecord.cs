namespace FiARouter.Core.Models;

/// <summary>Tracks per-request cost and diagnostic metadata.</summary>
public sealed record RequestRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;
    public string Provider { get; init; } = string.Empty;
    public string Model { get; init; } = string.Empty;
    public string RoutingMode { get; init; } = string.Empty;
    public int InputTokens { get; init; }
    public int OutputTokens { get; init; }
    public decimal EstimatedCostUsd { get; init; }
    public long LatencyMs { get; init; }
    public bool Success { get; init; }
    public bool UsedFallback { get; init; }
    public string? ErrorMessage { get; init; }
}
