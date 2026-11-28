namespace TaskMind.Application.Features.Planner.DTOs;

/// <summary>
/// Request body for POST /api/v1/planner/assistant.
/// </summary>
public sealed record PlanAssistantRequest(
    DateOnly? Date,
    string? TimeZone,
    string? PlanVersion,
    string? Mode,
    string? Instruction,
    string? Locale);

/// <summary>
/// Assistant response. Outcome is analysis, proposal or no_change.
/// </summary>
public sealed record AssistantResponse(
    string BasePlanVersion,
    string Outcome,
    string Summary,
    IReadOnlyList<InsightDto> Insights,
    IReadOnlyList<PlanChangeDto> Changes,
    DayPlanDto? ProposedPlan);

/// <summary>
/// Explanation produced by the assistant. IDs must reference existing records.
/// </summary>
public sealed record InsightDto(
    string Type,
    string Message,
    IReadOnlyList<Guid>? TaskIds,
    IReadOnlyList<Guid>? EventIds);

/// <summary>
/// A server-computed difference between the base and proposed plans.
/// </summary>
public sealed record PlanChangeDto(
    Guid TaskId,
    IntervalDto? From,
    IntervalDto? To,
    string Reason);

public sealed record IntervalDto(int StartMinute, int EndMinute);
