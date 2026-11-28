namespace TaskMind.Application.Common;

public sealed record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);

    public static Error NotFound(string entity, object id) =>
        new("NotFound", $"{entity} with id '{id}' was not found");

    public static Error Validation(string message) =>
        new("Validation", message);

    public static Error Conflict(string message) =>
        new("Conflict", message);

    public static Error Unauthorized(string message = "Unauthorized") =>
        new("Unauthorized", message);

    public static Error Forbidden(string message = "Forbidden") =>
        new("Forbidden", message);

    public static Error Internal(string message = "An internal error occurred") =>
        new("Internal", message);

    // Planner error codes are part of the public API contract and must stay stable.
    public static Error InvalidRequest(string message) =>
        new("invalid_request", message);

    public static Error PlannerUnauthorized(string message = "Authentication is required.") =>
        new("unauthorized", message);

    public static Error PlanStale(string message = "The plan inputs changed. Reload the day plan.") =>
        new("plan_stale", message);

    public static Error RateLimited(string message = "The AI request rate limit was exceeded.") =>
        new("rate_limited", message);

    public static Error InvalidAiResponse(string message = "The AI response did not match the required schema.") =>
        new("invalid_ai_response", message);

    public static Error AiProviderError(string message = "The AI provider failed to process the request.") =>
        new("ai_provider_error", message);

    public static Error AiUnavailable(string message = "The AI provider is not configured or is unavailable.") =>
        new("ai_unavailable", message);

    public static Error AiTimeout(string message = "The AI provider did not respond in time.") =>
        new("ai_timeout", message);
}
