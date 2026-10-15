using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Tasks.DTOs;
using TaskMind.Domain.Entities;

namespace TaskMind.Application.Features.Tasks.Commands.AddSubtask;

public class AddSubtaskCommandHandler : IRequestHandler<AddSubtaskCommand, Result<SubtaskResponse>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly ISubtaskRepository _subtaskRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public AddSubtaskCommandHandler(
        ITaskRepository taskRepository,
        ISubtaskRepository subtaskRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _taskRepository = taskRepository;
        _subtaskRepository = subtaskRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<SubtaskResponse>> Handle(AddSubtaskCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<SubtaskResponse>(Error.Unauthorized("User not authenticated"));
        }

        var task = await _taskRepository.GetByIdWithDetailsAsync(request.TaskId);
        if (task == null)
        {
            return Result.Failure<SubtaskResponse>(Error.NotFound("Task", request.TaskId));
        }

        if (task.UserId != userId)
        {
            return Result.Failure<SubtaskResponse>(Error.Forbidden("You don't have permission to add subtasks to this task"));
        }

        // Calculate next position
        var nextPosition = task.Subtasks.Any() ? task.Subtasks.Max(s => s.Position) + 1 : 0;

        var subtask = new Subtask(request.TaskId, request.Request.Title, nextPosition);
        
        task.AddSubtask(subtask);
        await _subtaskRepository.AddAsync(subtask);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<SubtaskResponse>.Success(new SubtaskResponse
        {
            Id = subtask.Id,
            Title = subtask.Title,
            IsCompleted = subtask.IsCompleted,
            Position = subtask.Position
        });
    }
}
