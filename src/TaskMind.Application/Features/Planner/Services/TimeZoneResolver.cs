using System.Collections.Concurrent;

namespace TaskMind.Application.Features.Planner.Services;

/// <summary>
/// Resolves IANA time zone identifiers on both Windows and Unix.
/// </summary>
public static class TimeZoneResolver
{
    private static readonly ConcurrentDictionary<string, TimeZoneInfo> Cache = new(StringComparer.Ordinal);

    public static bool TryResolve(string? id, out TimeZoneInfo timeZone, out string error)
    {
        timeZone = TimeZoneInfo.Utc;

        if (string.IsNullOrWhiteSpace(id))
        {
            error = "timeZone is required.";
            return false;
        }

        var trimmed = id.Trim();

        // The contract requires an IANA identifier, not a Windows display name.
        if (!trimmed.Contains('/') && !trimmed.Equals("UTC", StringComparison.OrdinalIgnoreCase))
        {
            error = "timeZone must be an IANA identifier, for example Europe/Kyiv.";
            return false;
        }

        if (Cache.TryGetValue(trimmed, out var cached))
        {
            timeZone = cached;
            error = string.Empty;
            return true;
        }

        if (TimeZoneInfo.TryFindSystemTimeZoneById(trimmed, out var found))
        {
            Cache[trimmed] = found;
            timeZone = found;
            error = string.Empty;
            return true;
        }

        if (TimeZoneInfo.TryConvertIanaIdToWindowsId(trimmed, out var windowsId)
            && !string.IsNullOrWhiteSpace(windowsId)
            && TimeZoneInfo.TryFindSystemTimeZoneById(windowsId, out found))
        {
            Cache[trimmed] = found;
            timeZone = found;
            error = string.Empty;
            return true;
        }

        error = $"Unknown time zone '{trimmed}'.";
        return false;
    }
}
