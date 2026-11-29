using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Tasks.DTOs;

namespace TaskMind.Application.Features.Tasks.Queries.GetTaskById;

public class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, Result<TaskResponse>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetTaskByIdQueryHandler(
        ITaskRepository taskRepository,
        ICategoryRepository categoryRepository,
        ICurrentUserService currentUserService)
    {
        _taskRepository = taskRepository;
        _categoryRepository = categoryRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<TaskResponse>> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<TaskResponse>(Error.Unauthorized("User not authenticated"));
        }

        var task = await _taskRepository.GetByIdWithDetailsAsync(request.TaskId);
        if (task == null)
        {
            return Result.Failure<TaskResponse>(Error.NotFound("Task", request.TaskId));
        }

        if (task.UserId != userId)
        {
            return Result.Failure<TaskResponse>(Error.Forbidden("You don't have permission to view this task"));
        }

        var now = request.Now ?? DateTime.UtcNow;

        string? categoryName = null;
        string? categoryColor = null;

        if (task.CategoryId.HasValue)
        {
            var category = await _categoryRepository.GetByIdAsync(task.CategoryId.Value);
            if (category != null)
            {
                categoryName = category.Name;
                categoryColor = category.Color;
            }
        }

        var response = new TaskResponse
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

        return Result<TaskResponse>.Success(response);
    }
}
