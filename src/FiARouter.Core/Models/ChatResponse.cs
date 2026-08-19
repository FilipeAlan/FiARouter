namespace FiARouter.Core.Models;

public sealed record ChatResponse
{
    public string Id { get; init; } = string.Empty;
    public string Model { get; init; } = string.Empty;
    public string Provider { get; init; } = string.Empty;
    public IReadOnlyList<ChatChoice> Choices { get; init; } = [];
    public UsageInfo? Usage { get; init; }
}
