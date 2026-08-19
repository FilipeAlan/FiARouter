namespace FiARouter.Core.Configuration;

public sealed class OpenAiProviderOptions : ProviderOptions
{
    public string DefaultModel { get; set; } = "gpt-4o-mini";
    public string BaseUrlDefault { get; set; } = "https://api.openai.com/v1/";
}
