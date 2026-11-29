using TaskMind.Domain.Enums;

namespace TaskMind.Application.Features.Planner.Models;

public enum PlanBlockKind
{
    Task = 0,
    Event = 1,
    Break = 2
}

/// <summary>
/// A single block in the day plan. Task and event blocks reference an existing record.
/// </summary>
public sealed record PlanBlock(
    PlanBlockKind Kind,
    Guid? SourceId,
    int StartMinute,
    int EndMinute,
    string Title,
    Priority? Priority,
    PlannerCategory? Category,
    bool? UsesDefaultEstimate,
    string? Color,
    bool? HasConflict);

public sealed record AllDayEvent(
    Guid Id,
    DateOnly Date,
    string Title,
    string Color);

public sealed record UnscheduledTask(
    Guid TaskId,
    string Title,
    int RequiredMinutes,
    bool UsesDefaultEstimate,
    string Reason,
    int LargestFreeWindowMinutes);

public sealed record PlanMetrics(
    int CapacityMinutes,
    int FreeMinutes,
    int ScheduledTaskCount,
    int LoadPercent);

/// <summary>
/// Pure result of the day planner. It contains no persistence concerns.
/// </summary>
public sealed record DayPlanComputation(
    DateOnly Date,
    string TimeZoneId,
    DateTimeOffset CalculatedAt,
    int WindowStartMinute,
    int WindowEndMinute,
    IReadOnlyList<Guid> TaskOrder,
    IReadOnlyList<PlanBlock> Blocks,
    IReadOnlyList<AllDayEvent> AllDayEvents,
    IReadOnlyList<MinuteInterval> FreeWindows,
    IReadOnlyList<UnscheduledTask> Unscheduled,
    PlanMetrics Metrics);
