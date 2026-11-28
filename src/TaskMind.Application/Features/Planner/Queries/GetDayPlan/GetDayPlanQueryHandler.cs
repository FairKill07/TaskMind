using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Planner.Abstractions;
using TaskMind.Application.Features.Planner.DTOs;
using TaskMind.Application.Features.Planner.Services;

namespace TaskMind.Application.Features.Planner.Queries.GetDayPlan;

public sealed class GetDayPlanQueryHandler : IRequestHandler<GetDayPlanQuery, Result<DayPlanDto>>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IPlannerSnapshotProvider _snapshotProvider;
    private readonly DayPlanner _planner;
    private readonly TimeProvider _timeProvider;

    public GetDayPlanQueryHandler(
        ICurrentUserService currentUserService,
        IPlannerSnapshotProvider snapshotProvider,
        DayPlanner planner,
        TimeProvider timeProvider)
    {
        _currentUserService = currentUserService;
        _snapshotProvider = snapshotProvider;
        _planner = planner;
        _timeProvider = timeProvider;
    }

    public async Task<Result<DayPlanDto>> Handle(
        GetDayPlanQuery request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<DayPlanDto>(Error.PlannerUnauthorized());
        }

        if (!TimeZoneResolver.TryResolve(request.TimeZone, out var timeZone, out var timeZoneError))
        {
            return Result.Failure<DayPlanDto>(Error.InvalidRequest(timeZoneError));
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
            return Result.Failure<DayPlanDto>(snapshotResult.Error);
        }

        var snapshot = snapshotResult.Value;
        var plan = _planner.Compute(snapshot, now);
        var planVersion = PlanVersionCalculator.Compute(snapshot);

        return Result.Success(PlanMapper.ToDto(plan, planVersion));
    }
}
