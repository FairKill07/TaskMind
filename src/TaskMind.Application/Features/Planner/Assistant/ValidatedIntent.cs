using TaskMind.Application.Features.Planner.DTOs;
using TaskMind.Application.Features.Planner.Models;

namespace TaskMind.Application.Features.Planner.Assistant;

/// <summary>
/// Validated and sanitized AI intent. The server only consumes this form.
/// </summary>
public sealed record ValidatedIntent(
    string? Summary,
    IReadOnlyList<InsightDto> Insights,
    IReadOnlyList<Guid> Order,
    IReadOnlyList<ValidatedPreferredWindow> PreferredWindows,
    IReadOnlyList<MinuteInterval> AvoidWindows,
    IReadOnlyDictionary<Guid, string> ChangeReasons,
    bool Feasible,
    string? Reason);

public sealed record ValidatedPreferredWindow(Guid TaskId, int StartMinute, int EndMinute);
