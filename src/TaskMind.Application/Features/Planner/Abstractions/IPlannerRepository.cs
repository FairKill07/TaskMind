using TaskMind.Application.Features.Planner.Models;

namespace TaskMind.Application.Features.Planner.Abstractions;

/// <summary>
/// Read-only data access required by the planner. Implementations must never write.
/// </summary>
public interface IPlannerRepository
{
    Task<PlannerUserRecord?> GetUserAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlannerTaskRecord>> GetActiveTasksAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlannerEventRecord>> GetEventsAsync(Guid userId, DateOnly date, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlannerCategoryRecord>> GetCategoriesAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken);
}
