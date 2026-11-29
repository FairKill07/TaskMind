using System.Collections.Concurrent;
using TaskMind.Application.Features.Planner.Abstractions;

namespace TaskMind.Application.Features.Planner.Services;

/// <summary>
/// Coalesces identical in-flight AI requests so parallel callers share one paid generation.
/// </summary>
public sealed class PlannerAiRequestCoalescer : IPlannerAiRequestCoalescer
{
    private readonly ConcurrentDictionary<string, Lazy<Task<AiCompletion>>> _inFlight = new(StringComparer.Ordinal);

    public async Task<AiCompletion> GetOrCreateAsync(
        string key,
        Func<CancellationToken, Task<AiCompletion>> factory,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(factory);

        var lazy = _inFlight.GetOrAdd(
            key,
            _ => new Lazy<Task<AiCompletion>>(
                () => ExecuteAsync(key, factory),
                LazyThreadSafetyMode.ExecutionAndPublication));

        return await lazy.Value.WaitAsync(cancellationToken);
    }

    private async Task<AiCompletion> ExecuteAsync(
        string key,
        Func<CancellationToken, Task<AiCompletion>> factory)
    {
        try
        {
            // The shared operation must not be cancelled by whichever caller happened to start it.
            return await factory(CancellationToken.None);
        }
        finally
        {
            _inFlight.TryRemove(key, out _);
        }
    }
}
