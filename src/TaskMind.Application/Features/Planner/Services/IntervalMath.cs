using TaskMind.Application.Features.Planner.Models;

namespace TaskMind.Application.Features.Planner.Services;

/// <summary>
/// Small, deterministic interval helpers. All intervals are half-open [start, end).
/// </summary>
public static class IntervalMath
{
    public static IReadOnlyList<MinuteInterval> Merge(IEnumerable<MinuteInterval> intervals)
    {
        var sorted = intervals
            .Where(i => i.EndMinute > i.StartMinute)
            .OrderBy(i => i.StartMinute)
            .ThenBy(i => i.EndMinute)
            .ToList();

        var result = new List<MinuteInterval>();
        foreach (var interval in sorted)
        {
            if (result.Count == 0)
            {
                result.Add(interval);
                continue;
            }

            var last = result[^1];
            if (interval.StartMinute <= last.EndMinute)
            {
                result[^1] = new MinuteInterval(last.StartMinute, Math.Max(last.EndMinute, interval.EndMinute));
            }
            else
            {
                result.Add(interval);
            }
        }

        return result;
    }

    public static IReadOnlyList<MinuteInterval> Subtract(
        IEnumerable<MinuteInterval> source,
        IEnumerable<MinuteInterval> remove)
    {
        var result = new List<MinuteInterval>();
        var removals = Merge(remove);

        foreach (var original in Merge(source))
        {
            var pieces = new List<MinuteInterval> { original };

            foreach (var cut in removals)
            {
                var next = new List<MinuteInterval>();
                foreach (var piece in pieces)
                {
                    if (cut.EndMinute <= piece.StartMinute || cut.StartMinute >= piece.EndMinute)
                    {
                        next.Add(piece);
                        continue;
                    }

                    if (cut.StartMinute > piece.StartMinute)
                    {
                        next.Add(new MinuteInterval(piece.StartMinute, cut.StartMinute));
                    }

                    if (cut.EndMinute < piece.EndMinute)
                    {
                        next.Add(new MinuteInterval(cut.EndMinute, piece.EndMinute));
                    }
                }

                pieces = next;
            }

            result.AddRange(pieces);
        }

        return Merge(result);
    }

    public static MinuteInterval? Intersect(int startA, int endA, int startB, int endB)
    {
        var start = Math.Max(startA, startB);
        var end = Math.Min(endA, endB);
        return end > start ? new MinuteInterval(start, end) : null;
    }

    /// <summary>
    /// Largest contiguous free pause between <paramref name="from"/> and <paramref name="to"/>.
    /// Meetings split free intervals, so a wall-clock gap containing a meeting does not count as rest.
    /// </summary>
    public static int LargestPause(IReadOnlyList<MinuteInterval> freeIntervals, int from, int to)
    {
        if (to <= from)
        {
            return 0;
        }

        var largest = 0;
        foreach (var interval in freeIntervals)
        {
            var start = Math.Max(interval.StartMinute, from);
            var end = Math.Min(interval.EndMinute, to);
            if (end > start)
            {
                largest = Math.Max(largest, end - start);
            }
        }

        return largest;
    }

    /// <summary>
    /// Finds the earliest free slot of the requested length in [from, to].
    /// </summary>
    public static MinuteInterval? FindSlot(
        IReadOnlyList<MinuteInterval> freeIntervals,
        int from,
        int to,
        int durationMinutes)
    {
        if (durationMinutes <= 0 || to <= from)
        {
            return null;
        }

        foreach (var interval in freeIntervals)
        {
            var start = Math.Max(interval.StartMinute, from);
            var end = Math.Min(interval.EndMinute, to);
            if (end - start >= durationMinutes)
            {
                return new MinuteInterval(start, start + durationMinutes);
            }
        }

        return null;
    }

    public static int Clamp(int value, int min, int max) => Math.Min(Math.Max(value, min), max);
}
