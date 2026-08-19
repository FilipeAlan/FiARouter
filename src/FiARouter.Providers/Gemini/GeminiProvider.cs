using FiARouter.Core.Contracts;
using FiARouter.Core.Models;
using Microsoft.Extensions.Logging;

namespace FiARouter.Providers.Gemini;

/// <summary>
/// Google Gemini provider stub.
/// Full implementation will use the Generative Language API (https://ai.google.dev/).
/// </summary>
public sealed class GeminiProvider : ILlmProvider
{
    public string Name => "gemini";

    private readonly HttpClient _http;
    private readonly ILogger<GeminiProvider> _logger;

    public GeminiProvider(HttpClient http, ILogger<GeminiProvider> logger)
    {
        _http = http;
        _logger = logger;
    }

    public Task<ChatResponse> ChatAsync(ChatRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogWarning("Gemini provider is not yet fully implemented.");
        throw new NotImplementedException("Gemini provider is not yet implemented. Contributions welcome.");
    }
}
