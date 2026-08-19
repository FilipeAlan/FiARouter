using FiARouter.Core.Contracts;
using FiARouter.Core.Models;
using Microsoft.Extensions.Logging;

namespace FiARouter.Routing;

/// <summary>
/// Rule-based routing engine.
/// Resolves an ordered list of providers based on the requested routing mode.
/// </summary>
public sealed class RuleBasedRoutingEngine : IRoutingEngine
{
    private readonly IReadOnlyList<ILlmProvider> _providers;
    private readonly ILogger<RuleBasedRoutingEngine> _logger;

    // Priority tables per mode (provider names, ordered).
    private static readonly IReadOnlyDictionary<string, string[]> ProviderPriority =
        new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            // cheap  → prioritize lowest estimated cost
            ["cheap"]    = ["openai", "gemini", "anthropic"],
            // balanced → balance quality and cost
            ["balanced"] = ["openai", "anthropic", "gemini"],
            // best   → prioritize quality
            ["best"]     = ["anthropic", "openai", "gemini"],
            // auto   → default heuristic (same as balanced for now)
            ["auto"]     = ["openai", "anthropic", "gemini"],
        };

    public RuleBasedRoutingEngine(IEnumerable<ILlmProvider> providers, ILogger<RuleBasedRoutingEngine> logger)
    {
        _providers = providers.ToList();
        _logger = logger;
    }

    public IReadOnlyList<ILlmProvider> Resolve(ChatRequest request)
    {
        var mode = string.IsNullOrWhiteSpace(request.RoutingMode) ? "auto" : request.RoutingMode;

        if (!ProviderPriority.TryGetValue(mode, out var priority))
        {
            _logger.LogWarning("Unknown routing mode '{Mode}'. Falling back to 'auto'.", mode);
            priority = ProviderPriority["auto"];
        }

        _logger.LogDebug("Resolving providers for routing mode '{Mode}'.", mode);

        var ordered = priority
            .Select(name => _providers.FirstOrDefault(p =>
                string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)))
            .Where(p => p is not null)
            .Cast<ILlmProvider>()
            .ToList();

        // Append any remaining providers not already listed (as extra fallback)
        foreach (var provider in _providers)
        {
            if (!ordered.Any(p => string.Equals(p.Name, provider.Name, StringComparison.OrdinalIgnoreCase)))
                ordered.Add(provider);
        }

        return ordered;
    }
}
