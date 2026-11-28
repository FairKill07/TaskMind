using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Events.DTOs;
using TaskMind.Domain.Entities;
using TaskMind.Domain.ValueObjects;

namespace TaskMind.Application.Features.Events.Commands.CreateEvent;

public class CreateEventCommandHandler : IRequestHandler<CreateEventCommand, Result<EventResponse>>
{
    private readonly IEventRepository _eventRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateEventCommandHandler(
        IEventRepository eventRepository,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork)
    {
        _eventRepository = eventRepository;
        _currentUserService = currentUserService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<EventResponse>> Handle(CreateEventCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<EventResponse>(Error.Unauthorized("User not authenticated"));
        }

        var req = request.Request;

        var eventEntity = new Event(
            userId,
            req.Title,
            req.Date,
            req.IsAllDay,
            req.StartTime,
            req.EndTime,
            Color.Create(req.Color)
        );

        await _eventRepository.AddAsync(eventEntity);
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
