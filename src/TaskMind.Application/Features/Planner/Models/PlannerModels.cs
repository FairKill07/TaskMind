using TaskStatus = TaskMind.Domain.Enums.TaskStatus;
using Priority = TaskMind.Domain.Enums.Priority;

namespace TaskMind.Application.Features.Planner.Models;

/// <summary>
/// Minimal user projection required by the planner. Contains no email or credentials.
/// </summary>
public sealed record PlannerUserRecord(
    Guid Id,
    TimeOnly WorkingHoursStart,
    TimeOnly WorkingHoursEnd);

/// <summary>
/// Minimal task projection required by the planner.
/// </summary>
public sealed record PlannerTaskRecord(
    Guid Id,
    string Title,
    TaskStatus Status,
    Priority Priority,
    DateTime? DueAt,
    int? EstimatedTimeMinutes,
    Guid? CategoryId, DateOnly? PlannedDate = null, TimeOnly? PlannedStart = null);

/// <summary>
/// Minimal event projection required by the planner.
/// </summary>
public sealed record PlannerEventRecord(
    Guid Id,
    string Title,
    DateOnly Date,
    bool IsAllDay,
    TimeOnly? StartTime,
    TimeOnly? EndTime,
    string Color);

/// <summary>
/// Minimal category projection required by the planner.
/// </summary>
public sealed record PlannerCategoryRecord(
    Guid Id,
    string Name,
    string Color);

/// <summary>
/// Task data used by the pure planner service.
/// </summary>
public sealed record PlannerTask(
    Guid Id,
    string Title,
    TaskStatus Status,
    Priority Priority,
    DateTime? DueAtUtc,
    int? EstimatedTimeMinutes,
    Guid? CategoryId, int? FixedStart = null);

/// <summary>
/// Event data used by the pure planner service. Times are minutes from local midnight.
/// </summary>
public sealed record PlannerEvent(
    Guid Id,
    string Title,
    DateOnly Date,
    bool IsAllDay,
    int? StartMinute,
    int? EndMinute,
    string Color);

/// <summary>
/// Category data used for display only.
/// </summary>
public sealed record PlannerCategory(
    Guid Id,
    string Name,
    string Color);

/// <summary>
/// Deterministic planner rules. The version participates in planVersion.
/// </summary>
public sealed record PlannerRules(
    int DefaultEstimateMinutes = 30,
    int BreakAfterWorkMinutes = 90,
    int BreakMinutes = 10,
    string Version = "planner-v1")
{
    public static readonly PlannerRules Default = new();
}

/// <summary>
/// Immutable snapshot of all significant inputs for one planner request.
/// </summary>
public sealed record PlannerSnapshot(
    Guid UserId,
    DateOnly Date,
    string TimeZoneId,
    TimeZoneInfo TimeZone,
    int WorkingStartMinute,
    int WorkingEndMinute,
    IReadOnlyList<PlannerTask> Tasks,
    IReadOnlyList<PlannerEvent> Events,
    IReadOnlyDictionary<Guid, PlannerCategory> Categories,
    PlannerRules Rules);

/// <summary>
/// Half-open interval of local minutes: [StartMinute, EndMinute).
/// </summary>
public sealed record MinuteInterval(int StartMinute, int EndMinute)
{
    public int Length => EndMinute - StartMinute;
}

/// <summary>
/// Soft preferred window for a task, in local minutes from midnight.
/// </summary>
public sealed record PreferredWindow(int StartMinute, int EndMinute);

/// <summary>
/// Soft preferences produced by the assistant intent.
/// </summary>
public sealed record PlannerPreferences(
    IReadOnlyList<Guid> OrderedTaskIds,
    IReadOnlyDictionary<Guid, PreferredWindow> PreferredWindows,
    IReadOnlyList<MinuteInterval> AvoidWindows)
{
    public static readonly PlannerPreferences Empty = new(
        Array.Empty<Guid>(),
        new Dictionary<Guid, PreferredWindow>(),
        Array.Empty<MinuteInterval>());
}
