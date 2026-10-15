using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Analytics.DTOs;

namespace TaskMind.Application.Features.Analytics.Queries.GetByCategory;

public class GetByCategoryQueryHandler : IRequestHandler<GetByCategoryQuery, Result<ByCategoryResponse>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetByCategoryQueryHandler(
        ITaskRepository taskRepository,
        ICategoryRepository categoryRepository,
        ICurrentUserService currentUserService)
    {
        _taskRepository = taskRepository;
        _categoryRepository = categoryRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ByCategoryResponse>> Handle(GetByCategoryQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<ByCategoryResponse>(Error.Unauthorized("User not authenticated"));
        }

        var now = request.Now ?? DateTime.UtcNow;
        var (startDate, endDate) = GetDateRange(request.Period, now);

        var tasks = await _taskRepository.GetTasksInRangeAsync(userId, startDate, endDate, cancellationToken);
        var categories = await _categoryRepository.GetAllAsync();

        var categoryStats = tasks
            .Where(t => t.CategoryId.HasValue)
            .GroupBy(t => t.CategoryId!.Value)
            .Select(g => new
            {
                CategoryId = g.Key,
                TotalTasks = g.Count(),
                CompletedTasks = g.Count(t => t.Status == Domain.Enums.TaskStatus.Done),
                HoursSpent = Math.Round(g.Sum(t => t.EstimatedTimeMinutes ?? 0) / 60.0, 1)
            })
            .ToList();

        var response = new ByCategoryResponse
        {
            Categories = categoryStats.Select(stat =>
            {
                var category = categories.FirstOrDefault(c => c.Id == stat.CategoryId);
                return new CategoryAnalyticsItem
                {
                    Name = category?.Name ?? "Unknown",
                    Color = category?.Color ?? "Gray",
                    TotalTasks = stat.TotalTasks,
                    CompletedTasks = stat.CompletedTasks,
                    HoursSpent = stat.HoursSpent
                };
            })
            .OrderByDescending(c => c.TotalTasks)
            .ToList()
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
