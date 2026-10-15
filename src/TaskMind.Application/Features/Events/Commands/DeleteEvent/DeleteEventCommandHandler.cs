using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;

namespace TaskMind.Application.Features.Events.Commands.DeleteEvent;

public class DeleteEventCommandHandler : IRequestHandler<DeleteEventCommand, Result<bool>>
{
    private readonly IEventRepository _eventRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteEventCommandHandler(
        IEventRepository eventRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _eventRepository = eventRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(DeleteEventCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<bool>(Error.Unauthorized("User not authenticated"));
        }

        var eventEntity = await _eventRepository.GetByIdAsync(request.EventId);
        if (eventEntity == null)
        {
            return Result.Failure<bool>(Error.NotFound("Event", request.EventId));
        }

        if (eventEntity.UserId != userId)
        {
            return Result.Failure<bool>(Error.Forbidden("You don't have permission to delete this event"));
        }

        await _eventRepository.DeleteAsync(eventEntity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
