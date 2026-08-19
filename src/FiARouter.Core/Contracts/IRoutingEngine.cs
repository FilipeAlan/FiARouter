using FiARouter.Core.Models;

namespace FiARouter.Core.Contracts;

/// <summary>Selects a provider/model for a given request.</summary>
public interface IRoutingEngine
{
    /// <summary>Returns an ordered list of providers to try (first = primary, rest = fallbacks).</summary>
    IReadOnlyList<ILlmProvider> Resolve(ChatRequest request);
}
