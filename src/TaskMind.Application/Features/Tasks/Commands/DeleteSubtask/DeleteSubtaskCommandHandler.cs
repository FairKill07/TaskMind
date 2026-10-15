using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;

namespace TaskMind.Application.Features.Tasks.Commands.DeleteSubtask;

public class DeleteSubtaskCommandHandler : IRequestHandler<DeleteSubtaskCommand, Result<bool>>
{
    private readonly ISubtaskRepository _subtaskRepository;
    private readonly ITaskRepository _taskRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteSubtaskCommandHandler(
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

    public async Task<Result<bool>> Handle(DeleteSubtaskCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<bool>(Error.Unauthorized("User not authenticated"));
        }

        var subtask = await _subtaskRepository.GetByIdAsync(request.SubtaskId);
        if (subtask == null)
        {
            return Result.Failure<bool>(Error.NotFound("Subtask", request.SubtaskId));
        }

        // Verify ownership through parent task
        var task = await _taskRepository.GetByIdAsync(subtask.TaskId);
        if (task == null)
        {
            return Result.Failure<bool>(Error.NotFound("Parent task", subtask.TaskId));
        }

        if (task.UserId != userId)
        {
            return Result.Failure<bool>(Error.Forbidden("You don't have permission to delete this subtask"));
        }

        await _subtaskRepository.DeleteAsync(subtask);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
