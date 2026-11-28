using TaskMind.Application.Common;
using TaskMind.Application.Features.Planner.Models;

namespace TaskMind.Application.Features.Planner.Abstractions;

/// <summary>
/// Builds the immutable planner snapshot for one user, date and time zone.
/// </summary>
public interface IPlannerSnapshotProvider
{
    Task<Result<PlannerSnapshot>> BuildAsync(
        Guid userId,
        DateOnly date,
        string? timeZoneId,
        CancellationToken cancellationToken);
}
