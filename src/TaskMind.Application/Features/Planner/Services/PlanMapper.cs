using TaskMind.Application.Features.Planner.DTOs;
using TaskMind.Application.Features.Planner.Models;

namespace TaskMind.Application.Features.Planner.Services;

/// <summary>
/// Maps a pure planner result to the public contract.
/// </summary>
public static class PlanMapper
{
    public static DayPlanDto ToDto(DayPlanComputation plan, string planVersion)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentException.ThrowIfNullOrWhiteSpace(planVersion);

        return new DayPlanDto(
            plan.Date,
            plan.TimeZoneId,
            plan.CalculatedAt,
            planVersion,
            plan.AllDayEvents
                .Select(e => new AllDayEventDto(e.Id, e.Date, e.Title, e.Color))
                .ToList(),
            plan.Blocks
                .Select(b => new PlanBlockDto(
                    KindToString(b.Kind),
                    b.SourceId,
                    b.StartMinute,
                    b.EndMinute,
                    b.Title,
                    b.Priority?.ToString(),
                    b.Category is null
                        ? null
                        : new CategoryDto(b.Category.Id, b.Category.Name, b.Category.Color),
                    b.UsesDefaultEstimate,
                    b.Color,
                    b.HasConflict))
                .ToList(),
            plan.FreeWindows
                .Select(w => new FreeWindowDto(w.StartMinute, w.EndMinute))
                .ToList(),
            plan.Unscheduled
                .Select(u => new UnscheduledTaskDto(
                    u.TaskId,
                    u.Title,
                    u.RequiredMinutes,
                    u.UsesDefaultEstimate,
                    u.Reason,
                    u.LargestFreeWindowMinutes))
                .ToList(),
            new PlanMetricsDto(
                plan.Metrics.CapacityMinutes,
                plan.Metrics.FreeMinutes,
                plan.Metrics.ScheduledTaskCount,
                plan.Metrics.LoadPercent));
    }

    private static string KindToString(PlanBlockKind kind) => kind switch
    {
        PlanBlockKind.Task => "task",
        PlanBlockKind.Event => "event",
        PlanBlockKind.Break => "break",
        _ => "unknown"
    };
}
