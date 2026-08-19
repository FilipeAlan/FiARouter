namespace FiARouter.Core.Configuration;

public class ProviderOptions
{
    public bool Enabled { get; set; } = true;
    public string ApiKey { get; set; } = string.Empty;
    public string? BaseUrl { get; set; }
    public int TimeoutSeconds { get; set; } = 60;
}
