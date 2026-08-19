namespace FiARouter.Core.Models;

public sealed record ChatChoice
{
    public int Index { get; init; }
    public ChatMessage Message { get; init; } = new();
    public string FinishReason { get; init; } = string.Empty;
}
