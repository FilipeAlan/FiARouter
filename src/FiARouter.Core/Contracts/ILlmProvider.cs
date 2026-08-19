using FiARouter.Core.Models;

namespace FiARouter.Core.Contracts;

/// <summary>Represents an LLM provider that can process chat requests.</summary>
public interface ILlmProvider
{
    string Name { get; }

    Task<ChatResponse> ChatAsync(
        ChatRequest request,
        CancellationToken cancellationToken = default);
}
