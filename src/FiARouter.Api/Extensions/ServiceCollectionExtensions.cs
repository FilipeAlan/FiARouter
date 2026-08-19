using FiARouter.Core.Configuration;
using FiARouter.Core.Contracts;
using FiARouter.Providers.Anthropic;
using FiARouter.Providers.Gemini;
using FiARouter.Providers.OpenAi;
using FiARouter.Routing;

namespace FiARouter.Api.Extensions;

internal static class ServiceCollectionExtensions
{
    internal static IServiceCollection AddFiARouter(this IServiceCollection services, IConfiguration configuration)
    {
        var routerOptions = configuration.GetSection(RouterOptions.SectionName).Get<RouterOptions>() ?? new RouterOptions();
        services.Configure<RouterOptions>(configuration.GetSection(RouterOptions.SectionName));

        // Register enabled providers
        if (routerOptions.OpenAi.Enabled)
        {
            services.AddHttpClient<OpenAiProvider>(client =>
            {
                var baseUrl = routerOptions.OpenAi.BaseUrl ?? routerOptions.OpenAi.BaseUrlDefault;
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", routerOptions.OpenAi.ApiKey);
                client.Timeout = TimeSpan.FromSeconds(routerOptions.OpenAi.TimeoutSeconds);
            });
            services.AddTransient<ILlmProvider>(sp => sp.GetRequiredService<OpenAiProvider>());
        }

        if (routerOptions.Anthropic.Enabled)
        {
            services.AddHttpClient<AnthropicProvider>(client =>
            {
                client.BaseAddress = new Uri(routerOptions.Anthropic.BaseUrl ?? "https://api.anthropic.com/v1/");
                client.DefaultRequestHeaders.Add("x-api-key", routerOptions.Anthropic.ApiKey);
                client.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
                client.Timeout = TimeSpan.FromSeconds(routerOptions.Anthropic.TimeoutSeconds);
            });
            services.AddTransient<ILlmProvider>(sp => sp.GetRequiredService<AnthropicProvider>());
        }

        if (routerOptions.Gemini.Enabled)
        {
            services.AddHttpClient<GeminiProvider>(client =>
            {
                client.BaseAddress = new Uri(routerOptions.Gemini.BaseUrl ?? "https://generativelanguage.googleapis.com/v1beta/");
                client.Timeout = TimeSpan.FromSeconds(routerOptions.Gemini.TimeoutSeconds);
            });
            services.AddTransient<ILlmProvider>(sp => sp.GetRequiredService<GeminiProvider>());
        }

        services.AddSingleton<IRoutingEngine, RuleBasedRoutingEngine>();
        services.AddSingleton<IRequestTracker, InMemoryRequestTracker>();

        return services;
    }
}
