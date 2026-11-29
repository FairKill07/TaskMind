namespace TaskMind.Application.Features.Planner.DTOs;

/// <summary>
/// Category attached to a task block.
/// </summary>
public sealed record CategoryDto(Guid Id, string Name, string Color);

/// <summary>
/// A block in the day plan. Kind is task, event or break.
/// </summary>
public sealed record PlanBlockDto(
    string Kind,
    Guid? SourceId,
    int StartMinute,
    int EndMinute,
    string Title,
    string? Priority,
    CategoryDto? Category,
    bool? UsesDefaultEstimate,
    string? Color,
    bool? HasConflict);

public sealed record AllDayEventDto(Guid Id, DateOnly Date, string Title, string Color);

/// <summary>
/// Free interval in local minutes from midnight: [StartMinute, EndMinute).
/// </summary>
public sealed record FreeWindowDto(int StartMinute, int EndMinute);

public sealed record UnscheduledTaskDto(
    Guid TaskId,
    string Title,
    int RequiredMinutes,
    bool UsesDefaultEstimate,
    string Reason,
    int LargestFreeWindowMinutes);

public sealed record PlanMetricsDto(
    int CapacityMinutes,
    int FreeMinutes,
    int ScheduledTaskCount,
    int LoadPercent);

/// <summary>
/// Base day plan returned by GET /api/v1/planner/day.
/// </summary>
public sealed record DayPlanDto(
    DateOnly Date,
    string TimeZone,
    DateTimeOffset CalculatedAt,
    string PlanVersion,
    IReadOnlyList<AllDayEventDto> AllDayEvents,
    IReadOnlyList<PlanBlockDto> Blocks,
    IReadOnlyList<FreeWindowDto> FreeWindows,
    IReadOnlyList<UnscheduledTaskDto> Unscheduled,
    PlanMetricsDto Metrics);
