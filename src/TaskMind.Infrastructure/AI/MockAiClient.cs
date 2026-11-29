using System.Text.Json;
using TaskMind.Application.Features.Planner.Abstractions;

namespace TaskMind.Infrastructure.AI;

/// <summary>
/// Mock AI provider for local development and testing. It returns valid JSON
/// that respects the schema but always proposes the base plan unchanged.
/// </summary>
public sealed class MockAiClient : IAiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public bool IsConfigured => true;

    public string ProviderName => "mock";

    public string ModelName => "echo-1";

    public Task<AiCompletion> CompleteJsonAsync(AiRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var response = request.Kind == AiRequestKind.Analysis
            ? BuildAnalysisResponse()
            : BuildSuggestionResponse();

        var completion = new AiCompletion(
            JsonSerializer.Serialize(response, JsonOptions),
            new AiTokenUsage(100, 50, 150));

        return Task.FromResult(completion);
    }

    private static object BuildAnalysisResponse()
    {
        return new
        {
            summary = "The day plan was analyzed. The mock provider does not change the schedule.",
            insights = new[]
            {
                new
                {
                    type = "general",
                    message = "This is a mock response. The base plan was returned unchanged.",
                    taskIds = Array.Empty<string>(),
                    eventIds = Array.Empty<string>()
                }
            },
            order = Array.Empty<string>(),
            preferredWindows = Array.Empty<object>(),
            avoidWindows = Array.Empty<object>(),
            changeReasons = Array.Empty<object>(),
            feasible = true,
            reason = (string?)null
        };
    }

    private static object BuildSuggestionResponse()
    {
        return new
        {
            summary = "The requested change was reviewed. The mock provider does not alter the schedule.",
            insights = new[]
            {
                new
                {
                    type = "general",
                    message = "This is a mock response. The base plan was returned unchanged.",
                    taskIds = Array.Empty<string>(),
                    eventIds = Array.Empty<string>()
                }
            },
            order = Array.Empty<string>(),
            preferredWindows = Array.Empty<object>(),
            avoidWindows = Array.Empty<object>(),
            changeReasons = Array.Empty<object>(),
            feasible = true,
            reason = (string?)null
        };
    }
}
