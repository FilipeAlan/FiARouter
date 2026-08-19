using FiARouter.Core.Contracts;
using FiARouter.Core.Models;
using FiARouter.Routing;
using Microsoft.Extensions.Logging.Abstractions;

namespace FiARouter.Tests;

public sealed class RuleBasedRoutingEngineTests
{
    private static ILlmProvider MakeProvider(string name)
    {
        var mock = new FakeProvider(name);
        return mock;
    }

    private static RuleBasedRoutingEngine BuildEngine(params string[] providerNames)
    {
        var providers = providerNames.Select(MakeProvider);
        return new RuleBasedRoutingEngine(providers, NullLogger<RuleBasedRoutingEngine>.Instance);
    }

    [Fact]
    public void Resolve_CheapMode_PrioritizesOpenAiFirst()
    {
        var engine = BuildEngine("anthropic", "openai", "gemini");
        var request = new ChatRequest { RoutingMode = "cheap" };

        var result = engine.Resolve(request);

        Assert.Equal("openai", result[0].Name);
    }

    [Fact]
    public void Resolve_BestMode_PrioritizesAnthropicFirst()
    {
        var engine = BuildEngine("openai", "anthropic", "gemini");
        var request = new ChatRequest { RoutingMode = "best" };

        var result = engine.Resolve(request);

        Assert.Equal("anthropic", result[0].Name);
    }

    [Fact]
    public void Resolve_BalancedMode_PrioritizesOpenAiFirst()
    {
        var engine = BuildEngine("gemini", "openai", "anthropic");
        var request = new ChatRequest { RoutingMode = "balanced" };

        var result = engine.Resolve(request);

        Assert.Equal("openai", result[0].Name);
    }

    [Fact]
    public void Resolve_AutoMode_ReturnsAtLeastOneProvider()
    {
        var engine = BuildEngine("openai");
        var request = new ChatRequest { RoutingMode = "auto" };

        var result = engine.Resolve(request);

        Assert.NotEmpty(result);
    }

    [Fact]
    public void Resolve_UnknownMode_FallsBackToAutoOrder()
    {
        var engine = BuildEngine("openai", "anthropic");
        var request = new ChatRequest { RoutingMode = "unknown-mode" };

        // Should not throw; falls back gracefully
        var result = engine.Resolve(request);

        Assert.NotEmpty(result);
    }

    [Fact]
    public void Resolve_IncludesAllRegisteredProviders()
    {
        var engine = BuildEngine("openai", "anthropic", "gemini");
        var request = new ChatRequest { RoutingMode = "cheap" };

        var result = engine.Resolve(request);

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void Resolve_EmptyMode_TreatsAsAuto()
    {
        var engine = BuildEngine("openai");
        var request = new ChatRequest { RoutingMode = string.Empty };

        var result = engine.Resolve(request);

        Assert.NotEmpty(result);
    }

    [Fact]
    public void Resolve_NoDuplicateProviders()
    {
        var engine = BuildEngine("openai", "anthropic", "gemini");
        var request = new ChatRequest { RoutingMode = "balanced" };

        var result = engine.Resolve(request);
        var distinct = result.Select(p => p.Name).Distinct().ToList();

        Assert.Equal(result.Count, distinct.Count);
    }

    // ---- Helpers ----

    private sealed class FakeProvider : ILlmProvider
    {
        public FakeProvider(string name) => Name = name;
        public string Name { get; }
        public Task<ChatResponse> ChatAsync(ChatRequest request, CancellationToken cancellationToken = default)
            => Task.FromResult(new ChatResponse { Provider = Name });
    }
}
