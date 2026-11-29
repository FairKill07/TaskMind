using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using TaskMind.Application.Features.Planner.Models;

namespace TaskMind.Application.Features.Planner.Services;

/// <summary>
/// Deterministic, opaque version of the significant planner inputs.
/// It intentionally does not include the current clock, titles or descriptions:
/// only changes that can alter the schedule should change the version.
/// </summary>
public static class PlanVersionCalculator
{
    public static string Compute(PlannerSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        var builder = new StringBuilder(1024);

        builder.Append("planner|1|")
            .Append(snapshot.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)).Append('|')
            .Append(snapshot.TimeZoneId).Append('|')
            .Append(snapshot.WorkingStartMinute).Append('|')
            .Append(snapshot.WorkingEndMinute).Append('|')
            .Append(snapshot.Rules.Version).Append('|')
            .Append(snapshot.Rules.DefaultEstimateMinutes).Append('|')
            .Append(snapshot.Rules.BreakAfterWorkMinutes).Append('|')
            .Append(snapshot.Rules.BreakMinutes).Append('|');

        foreach (var task in snapshot.Tasks.OrderBy(t => t.Id))
        {
            builder.Append("T:").Append(task.Id).Append('|')
                .Append((int)task.Status).Append('|')
                .Append((int)task.Priority).Append('|')
                .Append(task.FixedStart).Append('|')
                .Append(task.DueAtUtc.HasValue
                    ? EnsureUtc(task.DueAtUtc.Value).Ticks.ToString(CultureInfo.InvariantCulture)
                    : "-").Append('|')
                .Append(task.EstimatedTimeMinutes?.ToString(CultureInfo.InvariantCulture) ?? "-").Append('|')
                .Append(task.CategoryId?.ToString() ?? "-").Append('|');
        }

        foreach (var plannerEvent in snapshot.Events.OrderBy(e => e.Id))
        {
            builder.Append("E:").Append(plannerEvent.Id).Append('|')
                .Append(plannerEvent.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)).Append('|')
                .Append(plannerEvent.IsAllDay ? '1' : '0').Append('|')
                .Append(plannerEvent.StartMinute?.ToString(CultureInfo.InvariantCulture) ?? "-").Append('|')
                .Append(plannerEvent.EndMinute?.ToString(CultureInfo.InvariantCulture) ?? "-").Append('|');
        }

        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(builder.ToString()));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static DateTime EnsureUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };
}
