using FiARouter.Core.Contracts;
using FiARouter.Core.Models;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace FiARouter.Providers.OpenAi;

public sealed class OpenAiProvider : ILlmProvider
{
    public string Name => "openai";

    private readonly HttpClient _http;
    private readonly ILogger<OpenAiProvider> _logger;
    private readonly string _model;

    public OpenAiProvider(HttpClient http, ILogger<OpenAiProvider> logger, string model = "gpt-4o-mini")
    {
        _http = http;
        _logger = logger;
        _model = model;
    }

    public async Task<ChatResponse> ChatAsync(ChatRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Sending request to OpenAI model {Model}", _model);

        var body = new
        {
            model = request.Model ?? _model,
            messages = request.Messages.Select(m => new { role = m.Role, content = m.Content }),
            max_tokens = request.MaxTokens,
            temperature = request.Temperature
        };

        var response = await _http.PostAsJsonAsync("chat/completions", body, cancellationToken);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<OpenAiChatResponse>(cancellationToken: cancellationToken)
                   ?? throw new InvalidOperationException("Empty response from OpenAI.");

        return MapResponse(json);
    }

    private static ChatResponse MapResponse(OpenAiChatResponse json)
    {
        var choices = json.Choices.Select((c, i) => new ChatChoice
        {
            Index = i,
            FinishReason = c.FinishReason ?? string.Empty,
            Message = new ChatMessage { Role = c.Message.Role, Content = c.Message.Content }
        }).ToList();

        return new ChatResponse
        {
            Id = json.Id,
            Model = json.Model,
            Provider = "openai",
            Choices = choices,
            Usage = json.Usage is not null
                ? new UsageInfo
                {
                    PromptTokens = json.Usage.PromptTokens,
                    CompletionTokens = json.Usage.CompletionTokens
                }
                : null
        };
    }
}
