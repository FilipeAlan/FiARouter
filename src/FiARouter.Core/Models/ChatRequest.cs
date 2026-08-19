namespace FiARouter.Core.Models;

public sealed record ChatRequest
{
    /// <summary>Target routing mode: cheap, balanced, best, auto.</summary>
    public string RoutingMode { get; init; } = "auto";

    /// <summary>Optional explicit model override (bypasses routing if set).</summary>
    public string? Model { get; init; }

    public IReadOnlyList<ChatMessage> Messages { get; init; } = [];

    public int? MaxTokens { get; init; }

    public double? Temperature { get; init; }
}
