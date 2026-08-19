using System.Text.Json.Serialization;

namespace FiARouter.Providers.OpenAi;

internal sealed record OpenAiChatResponse
{
    [JsonPropertyName("id")] public string Id { get; init; } = string.Empty;
    [JsonPropertyName("model")] public string Model { get; init; } = string.Empty;
    [JsonPropertyName("choices")] public List<OpenAiChoice> Choices { get; init; } = [];
    [JsonPropertyName("usage")] public OpenAiUsage? Usage { get; init; }
}

internal sealed record OpenAiChoice
{
    [JsonPropertyName("message")] public OpenAiMessage Message { get; init; } = new();
    [JsonPropertyName("finish_reason")] public string? FinishReason { get; init; }
}

internal sealed record OpenAiMessage
{
    [JsonPropertyName("role")] public string Role { get; init; } = string.Empty;
    [JsonPropertyName("content")] public string Content { get; init; } = string.Empty;
}

internal sealed record OpenAiUsage
{
    [JsonPropertyName("prompt_tokens")] public int PromptTokens { get; init; }
    [JsonPropertyName("completion_tokens")] public int CompletionTokens { get; init; }
}
