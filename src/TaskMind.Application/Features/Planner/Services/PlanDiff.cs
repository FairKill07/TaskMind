using TaskMind.Application.Features.Planner.DTOs;
using TaskMind.Application.Features.Planner.Models;

namespace TaskMind.Application.Features.Planner.Services;

/// <summary>
/// Server-side comparison of the base and proposed plans.
/// The AI never supplies from/to intervals; they are derived here.
/// </summary>
public static class PlanDiff
{
    public static IReadOnlyList<PlanChangeDto> Compute(
        DayPlanComputation basePlan,
        DayPlanComputation proposedPlan,
        IReadOnlyDictionary<Guid, string>? reasons = null)
    {
        ArgumentNullException.ThrowIfNull(basePlan);
        ArgumentNullException.ThrowIfNull(proposedPlan);

        var baseIntervals = GetTaskIntervals(basePlan);
        var proposedIntervals = GetTaskIntervals(proposedPlan);

        var taskIds = baseIntervals.Keys
            .Union(proposedIntervals.Keys)
            .OrderBy(id => id)
            .ToList();

        var changes = new List<PlanChangeDto>();

        foreach (var taskId in taskIds)
        {
            baseIntervals.TryGetValue(taskId, out var from);
            proposedIntervals.TryGetValue(taskId, out var to);

            if (from == to)
            {
                continue;
            }

            var reason = reasons is not null && reasons.TryGetValue(taskId, out var provided) && !string.IsNullOrWhiteSpace(provided)
                ? provided
                : from is not null && to is null
                    ? "The task no longer fits after the assistant's changes."
                    : from is null && to is not null
                        ? "The task now fits after the assistant's changes."
                        : "Moved by the assistant.";

            changes.Add(new PlanChangeDto(taskId, from, to, reason));
        }

        return changes
            .OrderBy(c => c.To?.StartMinute ?? int.MaxValue)
            .ThenBy(c => c.From?.StartMinute ?? int.MaxValue)
            .ThenBy(c => c.TaskId)
            .ToList();
    }

    private static Dictionary<Guid, IntervalDto> GetTaskIntervals(DayPlanComputation plan)
    {
        return plan.Blocks
            .Where(b => b.Kind == PlanBlockKind.Task && b.SourceId.HasValue)
            .GroupBy(b => b.SourceId!.Value)
            .ToDictionary(
                g => g.Key,
                g =>
                {
                    var block = g.First();
                    return new IntervalDto(block.StartMinute, block.EndMinute);
                });
    }
}
