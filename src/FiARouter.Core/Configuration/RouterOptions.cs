namespace FiARouter.Core.Configuration;

public sealed class RouterOptions
{
    public const string SectionName = "Router";

    public string DefaultRoutingMode { get; set; } = "auto";
    public OpenAiProviderOptions OpenAi { get; set; } = new();
    public ProviderOptions Anthropic { get; set; } = new();
    public ProviderOptions Gemini { get; set; } = new();
}
