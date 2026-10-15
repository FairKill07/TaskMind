using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Tasks.DTOs;

namespace TaskMind.Application.Features.Tasks.Commands.UpdateSubtask;

public class UpdateSubtaskCommandHandler : IRequestHandler<UpdateSubtaskCommand, Result<SubtaskResponse>>
{
    private readonly ISubtaskRepository _subtaskRepository;
    private readonly ITaskRepository _taskRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSubtaskCommandHandler(
        ISubtaskRepository subtaskRepository,
        ITaskRepository taskRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _subtaskRepository = subtaskRepository;
        _taskRepository = taskRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<SubtaskResponse>> Handle(UpdateSubtaskCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<SubtaskResponse>(Error.Unauthorized("User not authenticated"));
        }

        var subtask = await _subtaskRepository.GetByIdAsync(request.SubtaskId);
        if (subtask == null)
        {
            return Result.Failure<SubtaskResponse>(Error.NotFound("Subtask", request.SubtaskId));
        }

        // Verify ownership through parent task
        var task = await _taskRepository.GetByIdAsync(subtask.TaskId);
        if (task == null)
        {
            return Result.Failure<SubtaskResponse>(Error.NotFound("Parent task", subtask.TaskId));
        }

        if (task.UserId != userId)
        {
            return Result.Failure<SubtaskResponse>(Error.Forbidden("You don't have permission to update this subtask"));
        }

        var req = request.Request;
        subtask.Update(req.Title, req.IsCompleted, req.Position);

        await _subtaskRepository.UpdateAsync(subtask);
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
