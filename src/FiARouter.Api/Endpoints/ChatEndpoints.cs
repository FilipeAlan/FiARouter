using FiARouter.Core.Contracts;
using FiARouter.Core.Models;

namespace FiARouter.Api.Endpoints;

internal static class ChatEndpoints
{
    internal static void MapChatEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/v1/chat/completions", HandleChatAsync)
           .WithName("ChatCompletions")
           .WithSummary("Route a chat completion request to the best available LLM provider.");
    }

    private static async Task<IResult> HandleChatAsync(
        ChatRequest request,
        IRoutingEngine router,
        IRequestTracker tracker,
        ILogger<Program> logger,
        CancellationToken cancellationToken)
    {
        var providers = router.Resolve(request);

        if (providers.Count == 0)
            return Results.Problem("No LLM providers are configured.", statusCode: 503);

        Exception? lastException = null;
        var usedFallback = false;

        foreach (var provider in providers)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                var response = await provider.ChatAsync(request, cancellationToken);
                sw.Stop();

                await tracker.RecordAsync(new RequestRecord
                {
                    Provider = provider.Name,
                    Model = response.Model,
                    RoutingMode = request.RoutingMode,
                    InputTokens = response.Usage?.PromptTokens ?? 0,
                    OutputTokens = response.Usage?.CompletionTokens ?? 0,
                    LatencyMs = sw.ElapsedMilliseconds,
                    Success = true,
                    UsedFallback = usedFallback
                }, cancellationToken);

                return Results.Ok(response);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                sw.Stop();
                lastException = ex;
                logger.LogWarning(ex, "Provider '{Provider}' failed. Trying next fallback.", provider.Name);

                await tracker.RecordAsync(new RequestRecord
                {
                    Provider = provider.Name,
                    Model = string.Empty,
                    RoutingMode = request.RoutingMode,
                    LatencyMs = sw.ElapsedMilliseconds,
                    Success = false,
                    UsedFallback = usedFallback,
                    ErrorMessage = ex.Message
                }, cancellationToken);

                usedFallback = true;
            }
        }

        logger.LogError(lastException, "All providers failed for routing mode '{Mode}'.", request.RoutingMode);
        return Results.Problem("All configured providers failed to process the request.", statusCode: 502);
    }
}
