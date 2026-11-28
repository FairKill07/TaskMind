using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Tasks.DTOs;

namespace TaskMind.Application.Features.Tasks.Queries.GetTasks;

public class GetTasksQueryHandler : IRequestHandler<GetTasksQuery, Result<List<TaskResponse>>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetTasksQueryHandler(
        ITaskRepository taskRepository,
        ICategoryRepository categoryRepository,
        ICurrentUserService currentUserService)
    {
        _taskRepository = taskRepository;
        _categoryRepository = categoryRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<TaskResponse>>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<List<TaskResponse>>(Error.Unauthorized("User not authenticated"));
        }

        var now = request.Now ?? DateTime.UtcNow;

        // Get all user's tasks with details
        var tasks = await _taskRepository.GetUserTasksWithDetailsAsync(
            userId,
            request.Status,
            request.Priority,
            request.CategoryId,
            request.Tag,
            request.Search
        );

        // Apply overdue filter if specified
        if (request.IsOverdue.HasValue)
        {
            tasks = tasks.Where(t => t.IsOverdue(now) == request.IsOverdue.Value).ToList();
        }

        // Apply sorting
        tasks = request.SortBy?.ToLower() switch
        {
            "priority" => tasks.OrderByDescending(t => t.Priority).ThenBy(t => t.DueAt).ToList(),
            "title" => tasks.OrderBy(t => t.Title).ToList(),
            "createdat" => tasks.OrderByDescending(t => t.CreatedAt).ToList(),
            _ => tasks.OrderBy(t => t.DueAt.HasValue ? 0 : 1).ThenBy(t => t.DueAt).ToList() // dueAt default
        };

        // Load categories for mapping
        var categoryIds = tasks.Where(t => t.CategoryId.HasValue).Select(t => t.CategoryId!.Value).Distinct().ToList();
        var categories = new Dictionary<Guid, Domain.Entities.Category>();
        
        foreach (var categoryId in categoryIds)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId);
            if (category != null)
            {
                categories[categoryId] = category;
            }
        }

        // Map to response
        var response = tasks.Select(task =>
        {
            string? categoryName = null;
            string? categoryColor = null;

            if (task.CategoryId.HasValue && categories.TryGetValue(task.CategoryId.Value, out var category))
            {
                categoryName = category.Name;
                categoryColor = category.Color;
            }

            return new TaskResponse
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                Priority = task.Priority,
                CategoryId = task.CategoryId,
                CategoryName = categoryName,
                CategoryColor = categoryColor,
                DueAt = task.DueAt,
                PlannedDate = task.PlannedDate,
                PlannedStart = task.PlannedStart,
                EstimatedTimeMinutes = task.EstimatedTimeMinutes,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt,
                CompletedAt = task.CompletedAt,
                ProgressPercent = task.CalculateProgressPercent(),
                IsOverdue = task.IsOverdue(now),
                Subtasks = task.Subtasks.OrderBy(s => s.Position).Select(s => new SubtaskResponse
                {
                    Id = s.Id,
                    Title = s.Title,
                    IsCompleted = s.IsCompleted,
                    Position = s.Position
                }).ToList(),
                Tags = task.Tags.Select(t => new TaskTagResponse
                {
                    Id = t.Id,
                    Name = t.Name
                }).ToList()
            };
        }).ToList();

        return Result<List<TaskResponse>>.Success(response);
    }
}
