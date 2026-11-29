namespace TaskMind.Application.Features.Planner.Assistant;

/// <summary>
/// Raw structured intent returned by the AI provider. All identifiers are strings here
/// because they are validated before they become domain identifiers.
/// </summary>
public sealed class AiIntent
{
    public string? Summary { get; set; }
    public List<AiInsight>? Insights { get; set; }
    public List<string>? Order { get; set; }
    public List<AiPreferredWindow>? PreferredWindows { get; set; }
    public List<AiAvoidWindow>? AvoidWindows { get; set; }
    public List<AiChangeReason>? ChangeReasons { get; set; }
    public bool? Feasible { get; set; }
    public string? Reason { get; set; }
}

public sealed class AiInsight
{
    public string? Type { get; set; }
    public string? Message { get; set; }
    public List<string>? TaskIds { get; set; }
    public List<string>? EventIds { get; set; }
}

public sealed class AiPreferredWindow
{
    public string? TaskId { get; set; }
    public int StartMinute { get; set; }
    public int EndMinute { get; set; }
}

public sealed class AiAvoidWindow
{
    public int StartMinute { get; set; }
    public int EndMinute { get; set; }
}

public sealed class AiChangeReason
{
    public string? TaskId { get; set; }
    public string? Reason { get; set; }
}
