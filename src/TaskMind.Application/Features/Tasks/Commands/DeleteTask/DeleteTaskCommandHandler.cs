using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;

namespace TaskMind.Application.Features.Tasks.Commands.DeleteTask;

public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, Result<bool>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTaskCommandHandler(
        ITaskRepository taskRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _taskRepository = taskRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<bool>(Error.Unauthorized("User not authenticated"));
        }

        var task = await _taskRepository.GetByIdAsync(request.TaskId);
        if (task == null)
        {
            return Result.Failure<bool>(Error.NotFound("Task", request.TaskId));
        }

        if (task.UserId != userId)
        {
            return Result.Failure<bool>(Error.Forbidden("You don't have permission to delete this task"));
        }

        await _taskRepository.DeleteAsync(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
