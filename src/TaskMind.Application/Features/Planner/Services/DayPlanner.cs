using TaskMind.Application.Features.Planner.Models;
using TaskStatus = TaskMind.Domain.Enums.TaskStatus;
using Priority = TaskMind.Domain.Enums.Priority;

namespace TaskMind.Application.Features.Planner.Services;

/// <summary>
/// Pure day planner. It receives the full input snapshot, the current time and the rules,
/// and returns a deterministic schedule without touching persistence.
/// </summary>
public sealed class DayPlanner
{
    public DayPlanComputation Compute(
        PlannerSnapshot snapshot,
        DateTimeOffset now,
        PlannerPreferences? preferences = null)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        preferences ??= PlannerPreferences.Empty;

        var rules = snapshot.Rules;
        var timeZone = snapshot.TimeZone;

        var localNow = TimeZoneInfo.ConvertTime(now, timeZone);
        var localToday = DateOnly.FromDateTime(localNow.DateTime);
        var isToday = localToday == snapshot.Date;

        var windowStart = snapshot.WorkingStartMinute;
        var windowEnd = snapshot.WorkingEndMinute;

        if (isToday)
        {
            // Start no earlier than the current minute, rounded up.
            var currentMinute = localNow.Hour * 60 + localNow.Minute;
            if (localNow.Second > 0 || localNow.Millisecond > 0)
            {
                currentMinute++;
            }

            windowStart = Math.Max(windowStart, currentMinute);
        }

        var capacity = Math.Max(0, windowEnd - windowStart);
        MinuteInterval? window = capacity > 0
            ? new MinuteInterval(windowStart, windowEnd)
            : null;

        var timedEvents = snapshot.Events
            .Where(e => !e.IsAllDay
                        && e.StartMinute.HasValue
                        && e.EndMinute.HasValue
                        && e.EndMinute.Value > e.StartMinute.Value)
            .Select(e => new TimedEvent(e, new MinuteInterval(e.StartMinute!.Value, e.EndMinute!.Value)))
            .OrderBy(x => x.Interval.StartMinute)
            .ThenBy(x => x.Interval.EndMinute)
            .ThenBy(x => x.Event.Id)
            .ToList();

        var allDayEvents = snapshot.Events
            .Where(e => e.IsAllDay)
            .OrderBy(e => e.Title, StringComparer.Ordinal)
            .ThenBy(e => e.Id)
            .Select(e => new AllDayEvent(e.Id, e.Date, e.Title, e.Color))
            .ToList();

        var eventConflicts = BuildEventConflicts(timedEvents);

        var busy = new List<MinuteInterval>();
        var blocks = new List<PlanBlock>();

        foreach (var timed in timedEvents)
        {
            if (window is not null)
            {
                var clipped = IntervalMath.Intersect(
                    timed.Interval.StartMinute,
                    timed.Interval.EndMinute,
                    window.StartMinute,
                    window.EndMinute);

                if (clipped is not null)
                {
                    busy.Add(clipped);
                }
            }

            blocks.Add(new PlanBlock(
                PlanBlockKind.Event,
                timed.Event.Id,
                timed.Interval.StartMinute,
                timed.Interval.EndMinute,
                timed.Event.Title,
                null,
                null,
                null,
                timed.Event.Color,
                eventConflicts[timed.Event.Id]));
        }

        foreach (var task in snapshot.Tasks.Where(t => t.FixedStart.HasValue))
        {
            var start = task.FixedStart!.Value;
            var end = start + (task.EstimatedTimeMinutes ?? rules.DefaultEstimateMinutes);
            busy.Add(new MinuteInterval(start, end));
            blocks.Add(new PlanBlock(PlanBlockKind.Task, task.Id, start, end, task.Title, task.Priority,
                task.CategoryId is Guid id ? snapshot.Categories.GetValueOrDefault(id) : null,
                task.EstimatedTimeMinutes is null, null, null));
        }
        var orderedTasks = OrderTasks(snapshot.Tasks.Where(t => t.FixedStart is null).ToList(), snapshot.Date, timeZone, preferences);

        var free = window is null
            ? new List<MinuteInterval>()
            : IntervalMath.Subtract(new[] { window }, busy).ToList();

        var workSinceBreak = 0;
        var unscheduled = new List<UnscheduledTask>();

        foreach (var task in orderedTasks)
        {
            var duration = task.EstimatedTimeMinutes is > 0
                ? task.EstimatedTimeMinutes.Value
                : rules.DefaultEstimateMinutes;
            var usesDefaultEstimate = task.EstimatedTimeMinutes is not > 0;

            PreferredWindow? preferred = preferences.PreferredWindows.TryGetValue(task.Id, out var preferredWindow)
                ? preferredWindow
                : null;

            var placement = FindPlacement(
                free,
                busy,
                windowStart,
                duration,
                workSinceBreak,
                rules.BreakAfterWorkMinutes,
                rules.BreakMinutes,
                preferred,
                preferences.AvoidWindows);

            if (placement is null)
            {
                var reason = DetermineUnscheduledReason(
                    capacity,
                    free,
                    duration,
                    workSinceBreak,
                    rules.BreakAfterWorkMinutes,
                    rules.BreakMinutes);

                unscheduled.Add(new UnscheduledTask(
                    task.Id,
                    task.Title,
                    duration,
                    usesDefaultEstimate,
                    reason.Code,
                    reason.LargestFreeWindowMinutes));

                continue;
            }

            if (placement.BreakStart.HasValue && placement.BreakEnd.HasValue)
            {
                blocks.Add(new PlanBlock(
                    PlanBlockKind.Break,
                    null,
                    placement.BreakStart.Value,
                    placement.BreakEnd.Value,
                    "Break",
                    null,
                    null,
                    null,
                    null,
                    null));

                busy.Add(new MinuteInterval(placement.BreakStart.Value, placement.BreakEnd.Value));
            }

            PlannerCategory? category = null;
            if (task.CategoryId.HasValue
                && snapshot.Categories.TryGetValue(task.CategoryId.Value, out var foundCategory))
            {
                category = foundCategory;
            }

            blocks.Add(new PlanBlock(
                PlanBlockKind.Task,
                task.Id,
                placement.TaskStart,
                placement.TaskEnd,
                task.Title,
                task.Priority,
                category,
                usesDefaultEstimate,
                null,
                null));

            busy.Add(new MinuteInterval(placement.TaskStart, placement.TaskEnd));
            workSinceBreak = placement.WorkSinceBreak;

            if (window is not null)
            {
                free = IntervalMath.Subtract(new[] { window }, busy).ToList();
            }
        }

        if (window is not null)
        {
            free = IntervalMath.Subtract(new[] { window }, busy).ToList();
        }

        var freeMinutes = free.Sum(i => i.Length);
        var scheduledTaskCount = blocks.Count(b => b.Kind == PlanBlockKind.Task);
        var loadPercent = capacity == 0
            ? 0
            : (int)Math.Round(100.0 * (capacity - freeMinutes) / capacity, MidpointRounding.AwayFromZero);

        loadPercent = IntervalMath.Clamp(loadPercent, 0, 100);

        var metrics = new PlanMetrics(capacity, freeMinutes, scheduledTaskCount, loadPercent);

        var sortedBlocks = blocks
            .OrderBy(b => b.StartMinute)
            .ThenBy(b => b.EndMinute)
            .ThenBy(b => (int)b.Kind)
            .ThenBy(b => b.SourceId)
            .ThenBy(b => b.Title, StringComparer.Ordinal)
            .ToList();

        return new DayPlanComputation(
            snapshot.Date,
            snapshot.TimeZoneId,
            now,
            windowStart,
            windowEnd,
            orderedTasks.Select(t => t.Id).ToList(),
            sortedBlocks,
            allDayEvents,
            free,
            unscheduled,
            metrics);
    }

    private static Dictionary<Guid, bool> BuildEventConflicts(IReadOnlyList<TimedEvent> timedEvents)
    {
        var conflicts = new Dictionary<Guid, bool>();

        foreach (var current in timedEvents)
        {
            var hasConflict = timedEvents.Any(other =>
                other.Event.Id != current.Event.Id
                && other.Interval.StartMinute < current.Interval.EndMinute
                && current.Interval.StartMinute < other.Interval.EndMinute);

            conflicts[current.Event.Id] = hasConflict;
        }

        return conflicts;
    }

    private static List<PlannerTask> OrderTasks(
        IReadOnlyList<PlannerTask> tasks,
        DateOnly date,
        TimeZoneInfo timeZone,
        PlannerPreferences preferences)
    {
        var ordered = tasks
            .OrderBy(t => GetGroup(t, date, timeZone))
            .ThenByDescending(t => (int)t.Priority)
            .ThenBy(t => t.DueAtUtc ?? DateTime.MaxValue)
            .ThenByDescending(t => t.Status == TaskStatus.InProgress)
            .ThenBy(t => t.Id)
            .ToList();

        if (preferences.OrderedTaskIds.Count == 0)
        {
            return ordered;
        }

        var orderIndex = new Dictionary<Guid, int>();
        for (var i = 0; i < preferences.OrderedTaskIds.Count; i++)
        {
            orderIndex[preferences.OrderedTaskIds[i]] = i;
        }

        return ordered
            .Select((task, defaultIndex) => new { Task = task, DefaultIndex = defaultIndex })
            .OrderBy(x => orderIndex.TryGetValue(x.Task.Id, out var index) ? index : int.MaxValue)
            .ThenBy(x => x.DefaultIndex)
            .Select(x => x.Task)
            .ToList();
    }

    private static int GetGroup(PlannerTask task, DateOnly date, TimeZoneInfo timeZone)
    {
        if (!task.DueAtUtc.HasValue)
        {
            return 2;
        }

        var dueUtc = EnsureUtc(task.DueAtUtc.Value);
        var dueLocal = TimeZoneInfo.ConvertTimeFromUtc(dueUtc, timeZone);
        var dueDate = DateOnly.FromDateTime(dueLocal);

        if (dueDate < date)
        {
            return 0;
        }

        return dueDate == date ? 1 : 2;
    }

    private static DateTime EnsureUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };

    private static Placement? FindPlacement(
        IReadOnlyList<MinuteInterval> free,
        IReadOnlyList<MinuteInterval> busy,
        int windowStart,
        int duration,
        int workSinceBreak,
        int breakAfterMinutes,
        int breakMinutes,
        PreferredWindow? preferred,
        IReadOnlyList<MinuteInterval> avoid)
    {
        if (duration <= 0 || free.Count == 0)
        {
            return null;
        }

        var needBreak = workSinceBreak >= breakAfterMinutes;

        var candidateStarts = new SortedSet<int>();
        foreach (var interval in free)
        {
            candidateStarts.Add(interval.StartMinute);

            if (preferred is not null
                && preferred.StartMinute >= interval.StartMinute
                && preferred.StartMinute < interval.EndMinute)
            {
                candidateStarts.Add(preferred.StartMinute);
            }

            foreach (var avoidWindow in avoid)
            {
                if (avoidWindow.EndMinute > interval.StartMinute
                    && avoidWindow.EndMinute < interval.EndMinute)
                {
                    candidateStarts.Add(avoidWindow.EndMinute);
                }
            }
        }

        Placement? best = null;
        var bestScore = double.MaxValue;
        var bestStart = int.MaxValue;

        foreach (var start in candidateStarts)
        {
            var interval = free.FirstOrDefault(i => start >= i.StartMinute && start < i.EndMinute);
            if (interval is null)
            {
                continue;
            }

            var pauseStart = windowStart;
            foreach (var block in busy)
            {
                if (block.EndMinute <= start && block.EndMinute > pauseStart)
                {
                    pauseStart = block.EndMinute;
                }
            }

            var naturalPause = start - pauseStart;
            var useNaturalPause = needBreak && naturalPause >= breakMinutes;
            var explicitBreak = needBreak && !useNaturalPause;

            var required = duration + (explicitBreak ? breakMinutes : 0);
            if (interval.EndMinute - start < required)
            {
                continue;
            }

            var taskStart = start + (explicitBreak ? breakMinutes : 0);
            var taskEnd = taskStart + duration;
            if (taskEnd > interval.EndMinute)
            {
                continue;
            }

            var score = 0.0;

            if (preferred is not null)
            {
                if (taskStart >= preferred.StartMinute && taskEnd <= preferred.EndMinute)
                {
                    // Fully inside the preferred window.
                }
                else if (taskEnd <= preferred.StartMinute)
                {
                    score += preferred.StartMinute - taskEnd;
                }
                else if (taskStart >= preferred.EndMinute)
                {
                    score += taskStart - preferred.EndMinute;
                }
                else
                {
                    // Partially overlaps the preferred window.
                    score += 1;
                }
            }

            foreach (var avoidWindow in avoid)
            {
                var overlap = Math.Min(taskEnd, avoidWindow.EndMinute)
                              - Math.Max(taskStart, avoidWindow.StartMinute);
                if (overlap > 0)
                {
                    score += overlap * 2.0;
                }
            }

            if (score < bestScore || (Math.Abs(score - bestScore) < 0.0001 && start < bestStart))
            {
                bestScore = score;
                bestStart = start;
                best = new Placement(
                    taskStart,
                    taskEnd,
                    explicitBreak ? start : null,
                    explicitBreak ? start + breakMinutes : null,
                    needBreak ? duration : workSinceBreak + duration);
            }
        }

        return best;
    }

    private static (string Code, int LargestFreeWindowMinutes) DetermineUnscheduledReason(
        int capacity,
        IReadOnlyList<MinuteInterval> free,
        int duration,
        int workSinceBreak,
        int breakAfterMinutes,
        int breakMinutes)
    {
        var largest = free.Count == 0 ? 0 : free.Max(i => i.Length);
        var totalFree = free.Sum(i => i.Length);

        if (capacity <= 0)
        {
            return ("working_time_over", largest);
        }

        var required = duration + (workSinceBreak >= breakAfterMinutes ? breakMinutes : 0);

        if (totalFree < duration)
        {
            return ("day_full", largest);
        }

        if (largest < required)
        {
            return ("no_continuous_window", largest);
        }

        return ("no_continuous_window", largest);
    }

    private sealed record TimedEvent(PlannerEvent Event, MinuteInterval Interval);

    private sealed record Placement(
        int TaskStart,
        int TaskEnd,
        int? BreakStart,
        int? BreakEnd,
        int WorkSinceBreak);
}
