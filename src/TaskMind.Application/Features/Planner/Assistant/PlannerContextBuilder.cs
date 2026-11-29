using System.Text.Json;
using TaskMind.Application.Features.Planner.Models;

namespace TaskMind.Application.Features.Planner.Assistant;

/// <summary>
/// Builds the minimal context sent to the AI provider.
/// It contains task identifiers and short titles, durations, constraints and busy intervals,
/// but never tokens, email addresses, full descriptions or event titles.
/// </summary>
public static class PlannerContextBuilder
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static string Build(
        PlannerSnapshot snapshot,
        DayPlanComputation plan,
        DateTimeOffset now,
        string? locale)
    {
        var localNow = TimeZoneInfo.ConvertTime(now, snapshot.TimeZone);
        var nowMinute = localNow.Hour * 60 + localNow.Minute;

        var tasks = snapshot.Tasks
            .OrderBy(t => t.Id)
            .Select(t => new
            {
                id = t.Id,
                title = Truncate(t.Title, 200),
                priority = t.Priority.ToString(),
                status = t.Status.ToString(),
                durationMinutes = t.EstimatedTimeMinutes is > 0
                    ? t.EstimatedTimeMinutes
                    : snapshot.Rules.DefaultEstimateMinutes,
                usesDefaultEstimate = t.EstimatedTimeMinutes is not > 0,
                dueDate = ToLocalDate(t.DueAtUtc, snapshot.TimeZone)
            })
            .ToList();

        var events = plan.Blocks
            .Where(b => b.Kind == PlanBlockKind.Event)
            .Select(b => new
            {
                id = b.SourceId,
                startMinute = b.StartMinute,
                endMinute = b.EndMinute,
                hasConflict = b.HasConflict ?? false
            })
            .ToList();

        var allDayEvents = plan.AllDayEvents
            .Select(e => new { id = e.Id, date = e.Date })
            .ToList();

        var unscheduled = plan.Unscheduled
            .Select(u => new
            {
                taskId = u.TaskId,
                title = Truncate(u.Title, 200),
                durationMinutes = u.RequiredMinutes,
                reason = u.Reason,
                largestFreeWindowMinutes = u.LargestFreeWindowMinutes
            })
            .ToList();

        var basePlan = plan.Blocks
            .Where(b => b.Kind != PlanBlockKind.Event)
            .Select(b => new
            {
                kind = b.Kind == PlanBlockKind.Task ? "task" : "break",
                sourceId = b.SourceId,
                startMinute = b.StartMinute,
                endMinute = b.EndMinute
            })
            .ToList();

        var context = new
        {
            date = snapshot.Date,
            timeZone = snapshot.TimeZoneId,
            locale = string.IsNullOrWhiteSpace(locale) ? "en" : locale,
            nowMinute,
            workingWindow = new
            {
                startMinute = snapshot.WorkingStartMinute,
                endMinute = snapshot.WorkingEndMinute
            },
            rules = new
            {
                defaultEstimateMinutes = snapshot.Rules.DefaultEstimateMinutes,
                breakAfterWorkMinutes = snapshot.Rules.BreakAfterWorkMinutes,
                breakMinutes = snapshot.Rules.BreakMinutes
            },
            metrics = new
            {
                capacityMinutes = plan.Metrics.CapacityMinutes,
                freeMinutes = plan.Metrics.FreeMinutes,
                scheduledTaskCount = plan.Metrics.ScheduledTaskCount,
                loadPercent = plan.Metrics.LoadPercent
            },
            tasks,
            events,
            allDayEvents,
            unscheduled,
            basePlan
        };

        return JsonSerializer.Serialize(context, JsonOptions);
    }

    private static DateOnly? ToLocalDate(DateTime? dueAtUtc, TimeZoneInfo timeZone)
    {
        if (!dueAtUtc.HasValue)
        {
            return null;
        }

        var utc = dueAtUtc.Value.Kind switch
        {
            DateTimeKind.Utc => dueAtUtc.Value,
            DateTimeKind.Local => dueAtUtc.Value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(dueAtUtc.Value, DateTimeKind.Utc)
        };

        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(utc, timeZone));
    }

    private static string Truncate(string value, int maxLength)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return value.Length <= maxLength ? value : value[..maxLength];
    }
}
