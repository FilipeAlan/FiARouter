using FiARouter.Core.Contracts;
using FiARouter.Core.Models;
using Microsoft.Extensions.Logging;

namespace FiARouter.Providers.Anthropic;

/// <summary>
/// Anthropic Claude provider stub.
/// Full implementation will use the Messages API (https://docs.anthropic.com/en/api/messages).
/// </summary>
public sealed class AnthropicProvider : ILlmProvider
{
    public string Name => "anthropic";

    private readonly HttpClient _http;
    private readonly ILogger<AnthropicProvider> _logger;

    public AnthropicProvider(HttpClient http, ILogger<AnthropicProvider> logger)
    {
        _http = http;
        _logger = logger;
    }

    public Task<ChatResponse> ChatAsync(ChatRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogWarning("Anthropic provider is not yet fully implemented.");
        throw new NotImplementedException("Anthropic provider is not yet implemented. Contributions welcome.");
    }
}
