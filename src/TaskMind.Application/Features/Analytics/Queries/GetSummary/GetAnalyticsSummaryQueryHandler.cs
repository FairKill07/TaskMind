using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Analytics.DTOs;

namespace TaskMind.Application.Features.Analytics.Queries.GetSummary;

public class GetAnalyticsSummaryQueryHandler : IRequestHandler<GetAnalyticsSummaryQuery, Result<AnalyticsSummaryResponse>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetAnalyticsSummaryQueryHandler(
        ITaskRepository taskRepository,
        ICurrentUserService currentUserService)
    {
        _taskRepository = taskRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<AnalyticsSummaryResponse>> Handle(GetAnalyticsSummaryQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<AnalyticsSummaryResponse>(Error.Unauthorized("User not authenticated"));
        }

        var now = request.Now ?? DateTime.UtcNow;
        var (startDate, endDate) = GetDateRange(request.Period, now);

        var tasks = await _taskRepository.GetTasksInRangeAsync(userId, startDate, endDate, cancellationToken);

        var totalTasks = tasks.Count;
        var completedTasks = tasks.Count(t => t.Status == Domain.Enums.TaskStatus.Done);
        var completionRate = totalTasks > 0 ? Math.Round((double)completedTasks / totalTasks * 100, 1) : 0;
        var overdueTasks = tasks.Count(t => t.DueAt.HasValue && t.DueAt.Value < now && t.Status != Domain.Enums.TaskStatus.Done);
        var hoursTracked = Math.Round(tasks.Sum(t => t.EstimatedTimeMinutes ?? 0) / 60.0, 1);

        var response = new AnalyticsSummaryResponse
        {
            TotalTasks = totalTasks,
            CompletedTasks = completedTasks,
            CompletionRate = completionRate,
            OverdueTasks = overdueTasks,
            HoursTracked = hoursTracked
        };

        return Result.Success(response);
    }

    private (DateTime startDate, DateTime endDate) GetDateRange(string period, DateTime now)
    {
        return period.ToLower() switch
        {
            "day" => (now.Date, now.Date.AddDays(1).AddTicks(-1)),
            "week" => (now.Date.AddDays(-(int)now.DayOfWeek), now.Date.AddDays(7 - (int)now.DayOfWeek).AddTicks(-1)),
            "month" => (new DateTime(now.Year, now.Month, 1), new DateTime(now.Year, now.Month, 1).AddMonths(1).AddTicks(-1)),
            "year" => (new DateTime(now.Year, 1, 1), new DateTime(now.Year, 12, 31, 23, 59, 59)),
            _ => (now.Date.AddDays(-7), now.Date.AddDays(1).AddTicks(-1))
        };
    }
}
