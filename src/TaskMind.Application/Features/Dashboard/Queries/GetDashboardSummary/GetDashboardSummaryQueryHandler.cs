using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Dashboard.DTOs;

namespace TaskMind.Application.Features.Dashboard.Queries.GetDashboardSummary;

public class GetDashboardSummaryQueryHandler : IRequestHandler<GetDashboardSummaryQuery, Result<DashboardSummaryResponse>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IEventRepository _eventRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetDashboardSummaryQueryHandler(
        ITaskRepository taskRepository,
        IEventRepository eventRepository,
        ICategoryRepository categoryRepository,
        ICurrentUserService currentUserService)
    {
        _taskRepository = taskRepository;
        _eventRepository = eventRepository;
        _categoryRepository = categoryRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<DashboardSummaryResponse>> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<DashboardSummaryResponse>(Error.Unauthorized("User not authenticated"));
        }

        // Get all user tasks
        var allTasks = await _taskRepository.GetUserTasksWithDetailsAsync(userId);

        // Calculate tasks summary
        var totalTasks = allTasks.Count;
        var completedTasks = allTasks.Count(t => t.Status == Domain.Enums.TaskStatus.Done);
        var inProgressTasks = allTasks.Count(t => t.Status == Domain.Enums.TaskStatus.InProgress);
        var todoTasks = allTasks.Count(t => t.Status == Domain.Enums.TaskStatus.Todo);
        var now = DateTime.UtcNow;
        var overdueTasks = allTasks.Count(t => 
            t.Status != Domain.Enums.TaskStatus.Done && 
            t.DueAt.HasValue && 
            t.DueAt.Value < now);

        var completionRate = totalTasks > 0 
            ? Math.Round((decimal)completedTasks / totalTasks * 100, 2) 
            : 0;

        var tasksSummary = new TasksSummary
        {
            TotalTasks = totalTasks,
            CompletedTasks = completedTasks,
            InProgressTasks = inProgressTasks,
            OverdueTasks = overdueTasks,
            TodoTasks = todoTasks,
            CompletionRate = completionRate
        };

        // Get upcoming events (next 7 days)
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var nextWeek = today.AddDays(7);
        var upcomingEvents = await _eventRepository.GetByDateRangeAsync(userId, today, nextWeek);

        var upcomingEventDtos = upcomingEvents.Select(e => new UpcomingEventDto
        {
            Id = e.Id,
            Title = e.Title,
            Date = e.Date,
            IsAllDay = e.IsAllDay,
            StartTime = e.StartTime,
            EndTime = e.EndTime,
            Color = e.Color.Value
        }).ToList();

        // Get today's tasks
        var todayDate = DateOnly.FromDateTime(DateTime.UtcNow);
        var todayTasks = allTasks
            .Where(t => t.DueAt.HasValue && DateOnly.FromDateTime(t.DueAt.Value) == todayDate)
            .OrderBy(t => t.Priority)
            .ThenBy(t => t.DueAt)
            .ToList();

        // Get categories for today's tasks
        var categoryIds = todayTasks
            .Where(t => t.CategoryId.HasValue)
            .Select(t => t.CategoryId!.Value)
            .Distinct()
            .ToList();
        
        var categories = new Dictionary<Guid, Domain.Entities.Category>();
        foreach (var categoryId in categoryIds)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId);
            if (category != null)
            {
                categories[categoryId] = category;
            }
        }

        var todayTaskDtos = todayTasks.Select(t =>
        {
            Domain.Entities.Category? category = null;
            if (t.CategoryId.HasValue)
            {
                categories.TryGetValue(t.CategoryId.Value, out category);
            }
            
            return new TodayTaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Status = t.Status.ToString(),
                Priority = t.Priority.ToString(),
                CategoryName = category?.Name,
                CategoryColor = category?.Color
            };
        }).ToList();

        var response = new DashboardSummaryResponse
        {
            Tasks = tasksSummary,
            UpcomingEvents = upcomingEventDtos,
            TodayTasks = todayTaskDtos
        };

        return Result<DashboardSummaryResponse>.Success(response);
    }
}
