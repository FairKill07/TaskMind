using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Events.DTOs;
using TaskMind.Domain.ValueObjects;

namespace TaskMind.Application.Features.Events.Commands.UpdateEvent;

public class UpdateEventCommandHandler : IRequestHandler<UpdateEventCommand, Result<EventResponse>>
{
    private readonly IEventRepository _eventRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEventCommandHandler(
        IEventRepository eventRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _eventRepository = eventRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<EventResponse>> Handle(UpdateEventCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<EventResponse>(Error.Unauthorized("User not authenticated"));
        }

        var eventEntity = await _eventRepository.GetByIdAsync(request.EventId);
        if (eventEntity == null)
        {
            return Result.Failure<EventResponse>(Error.NotFound("Event", request.EventId));
        }

        if (eventEntity.UserId != userId)
        {
            return Result.Failure<EventResponse>(Error.Forbidden("You don't have permission to update this event"));
        }

        var req = request.Request;

        eventEntity.Update(
            req.Title,
            req.Date,
            req.IsAllDay,
            req.StartTime,
            req.EndTime,
            Color.Create(req.Color)
        );

        await _eventRepository.UpdateAsync(eventEntity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new EventResponse
        {
            Id = eventEntity.Id,
            Title = eventEntity.Title,
            Date = eventEntity.Date,
            IsAllDay = eventEntity.IsAllDay,
            StartTime = eventEntity.StartTime,
            EndTime = eventEntity.EndTime,
            Color = eventEntity.Color.Value
        };

        return Result<EventResponse>.Success(response);
    }
}
