using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Planner.Abstractions;
using TaskMind.Application.Features.Planner.Assistant;
using TaskMind.Application.Features.Planner.DTOs;
using TaskMind.Application.Features.Planner.Services;

namespace TaskMind.Application.Features.Planner.Commands.RunAssistant;

public sealed class RunPlannerAssistantCommandHandler
    : IRequestHandler<RunPlannerAssistantCommand, Result<AssistantResponse>>
{
    private const int MaxInstructionLength = 1000;

    private readonly ICurrentUserService _currentUserService;
    private readonly IPlannerSnapshotProvider _snapshotProvider;
    private readonly DayPlanner _planner;
    private readonly PlannerAssistant _assistant;
    private readonly TimeProvider _timeProvider;

    public RunPlannerAssistantCommandHandler(
        ICurrentUserService currentUserService,
        IPlannerSnapshotProvider snapshotProvider,
        DayPlanner planner,
        PlannerAssistant assistant,
        TimeProvider timeProvider)
    {
        _currentUserService = currentUserService;
        _snapshotProvider = snapshotProvider;
        _planner = planner;
        _assistant = assistant;
        _timeProvider = timeProvider;
    }

    public async Task<Result<AssistantResponse>> Handle(
        RunPlannerAssistantCommand command,
        CancellationToken cancellationToken)
    {
        var request = command.Request;
        if (request is null)
        {
            return Result.Failure<AssistantResponse>(Error.InvalidRequest("The request body is required."));
        }

        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<AssistantResponse>(Error.PlannerUnauthorized());
        }

        var validationError = Validate(request);
        if (validationError is not null)
        {
            return Result.Failure<AssistantResponse>(validationError);
        }

        if (!TimeZoneResolver.TryResolve(request.TimeZone, out var timeZone, out var timeZoneError))
        {
            return Result.Failure<AssistantResponse>(Error.InvalidRequest(timeZoneError));
        }

        var now = _timeProvider.GetUtcNow();
        var date = request.Date
                   ?? DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, timeZone).DateTime);

        var snapshotResult = await _snapshotProvider.BuildAsync(
            userId,
            date,
            request.TimeZone,
            cancellationToken);

        if (snapshotResult.IsFailure)
        {
            return Result.Failure<AssistantResponse>(snapshotResult.Error);
        }

        var snapshot = snapshotResult.Value;
        var basePlan = _planner.Compute(snapshot, now);
        var baseVersion = PlanVersionCalculator.Compute(snapshot);

        if (!string.Equals(baseVersion, request.PlanVersion, StringComparison.Ordinal))
        {
            return Result.Failure<AssistantResponse>(Error.PlanStale());
        }

        var assistantResult = await _assistant.RunAsync(
            snapshot,
            basePlan,
            baseVersion,
            request,
            cancellationToken);

        if (assistantResult.IsFailure)
        {
            return assistantResult;
        }

        // Re-check freshness after the provider call before returning the proposal.
        var freshSnapshotResult = await _snapshotProvider.BuildAsync(
            userId,
            date,
            request.TimeZone,
            cancellationToken);

        if (freshSnapshotResult.IsFailure)
        {
            return Result.Failure<AssistantResponse>(freshSnapshotResult.Error);
        }

        var freshVersion = PlanVersionCalculator.Compute(freshSnapshotResult.Value);
        if (!string.Equals(freshVersion, baseVersion, StringComparison.Ordinal))
        {
            return Result.Failure<AssistantResponse>(Error.PlanStale());
        }

        return assistantResult;
    }

    private static Error? Validate(PlanAssistantRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Mode))
        {
            return Error.InvalidRequest("mode is required and must be 'analyze' or 'suggest'.");
        }

        var mode = request.Mode.Trim().ToLowerInvariant();
        if (mode is not ("analyze" or "suggest"))
        {
            return Error.InvalidRequest("mode must be 'analyze' or 'suggest'.");
        }

        if (string.IsNullOrWhiteSpace(request.TimeZone))
        {
            return Error.InvalidRequest("timeZone is required.");
        }

        if (string.IsNullOrWhiteSpace(request.PlanVersion))
        {
            return Error.InvalidRequest("planVersion is required.");
        }

        if (request.Instruction is { Length: > MaxInstructionLength })
        {
            return Error.InvalidRequest($"instruction must not exceed {MaxInstructionLength} characters.");
        }

        if (request.Date.HasValue && request.Date.Value == default)
        {
            return Error.InvalidRequest("date is invalid.");
        }

        if (request.Locale is { Length: > 20 })
        {
            return Error.InvalidRequest("locale is invalid.");
        }

        return null;
    }
}
