using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace TaskMind.Infrastructure.Services;

/// <summary>
/// Simple per-user rate limiter for planner assistant requests.
/// Production deployments should use a distributed cache or Redis.
/// </summary>
public sealed class PlannerRateLimiter
{
    private readonly ConcurrentDictionary<Guid, UserRateLimitState> _userStates = new();
    private readonly ILogger<PlannerRateLimiter> _logger;

    public PlannerRateLimiter(ILogger<PlannerRateLimiter> logger)
    {
        _logger = logger;
    }

    public (bool Allowed, int? RetryAfterSeconds) CheckLimit(Guid userId, int maxRequestsPerMinute = 5)
    {
        var now = DateTimeOffset.UtcNow;
        var state = _userStates.GetOrAdd(userId, _ => new UserRateLimitState());

        lock (state)
        {
            state.RequestTimestamps.RemoveAll(ts => now - ts > TimeSpan.FromMinutes(1));

            if (state.RequestTimestamps.Count >= maxRequestsPerMinute)
            {
                var oldestRequest = state.RequestTimestamps.Min();
                var retryAfter = (int)Math.Ceiling((oldestRequest.AddMinutes(1) - now).TotalSeconds);

                _logger.LogWarning(
                    "Planner assistant rate limit exceeded. UserId={UserId} RequestsInWindow={Count} Limit={Limit}",
                    userId,
                    state.RequestTimestamps.Count,
                    maxRequestsPerMinute);

                return (false, Math.Max(1, retryAfter));
            }

            state.RequestTimestamps.Add(now);
            return (true, null);
        }
    }

    private sealed class UserRateLimitState
    {
        public List<DateTimeOffset> RequestTimestamps { get; } = new();
    }
}
