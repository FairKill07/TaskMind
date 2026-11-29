using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Tasks.DTOs;
using TaskMind.Domain.Entities;

namespace TaskMind.Application.Features.Tasks.Commands.CreateTask;

public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, Result<TaskResponse>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly ITagRepository _tagRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTaskCommandHandler(
        ITaskRepository taskRepository,
        ITagRepository tagRepository,
        ICategoryRepository categoryRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _taskRepository = taskRepository;
        _tagRepository = tagRepository;
        _categoryRepository = categoryRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<TaskResponse>> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<TaskResponse>(Error.Unauthorized("User not authenticated"));
        }

        var req = request.Request;
        if (!TaskTitlePolicy.IsNeutral(req.Title))
            return Result.Failure<TaskResponse>(Error.Validation(TaskTitlePolicy.Message));

        // Validate category exists if provided
        if (req.CategoryId.HasValue)
        {
            var category = await _categoryRepository.GetByIdAsync(req.CategoryId.Value);
            if (category == null)
            {
                return Result.Failure<TaskResponse>(Error.NotFound("Category", req.CategoryId.Value));
            }
        }

        // Create task
        var task = new Domain.Entities.Task(
            userId,
            req.Title,
            req.Description,
            req.Priority,
            req.CategoryId,
            req.DueAt,
            req.EstimatedTimeMinutes
        );

        // Handle tags - create or find existing
        if (req.Tags != null && req.Tags.Any())
        {
            var uniqueTags = req.Tags.Select(t => t.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            
            foreach (var tagName in uniqueTags)
            {
                var existingTag = await _tagRepository.GetByNameAsync(tagName, userId);
                if (existingTag != null)
                {
                    task.AddTag(existingTag);
                }
                else
                {
                    var newTag = new Tag(userId, tagName);
                    await _tagRepository.AddAsync(newTag);
                    task.AddTag(newTag);
                }
            }
        }

        await _taskRepository.AddAsync(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Map to response
        var response = await MapToResponse(task);
        
        return Result<TaskResponse>.Success(response);
    }

    private async Task<TaskResponse> MapToResponse(Domain.Entities.Task task)
    {
        var now = DateTime.UtcNow;
        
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
            EstimatedTimeMinutes = task.EstimatedTimeMinutes,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt,
            CompletedAt = task.CompletedAt,
            ProgressPercent = task.CalculateProgressPercent(),
            IsOverdue = task.IsOverdue(now),
            Subtasks = task.Subtasks.Select(s => new SubtaskResponse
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
    }
}
