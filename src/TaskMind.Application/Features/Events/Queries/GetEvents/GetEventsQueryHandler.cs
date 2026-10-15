using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Events.DTOs;

namespace TaskMind.Application.Features.Events.Queries.GetEvents;

public class GetEventsQueryHandler : IRequestHandler<GetEventsQuery, Result<List<EventResponse>>>
{
    private readonly IEventRepository _eventRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetEventsQueryHandler(
        IEventRepository eventRepository,
        ICurrentUserService currentUserService)
    {
        _eventRepository = eventRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<EventResponse>>> Handle(GetEventsQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result.Failure<List<EventResponse>>(Error.Unauthorized("User not authenticated"));
        }

        var events = await _eventRepository.GetByDateRangeAsync(userId, request.StartDate, request.EndDate);

        var response = events.Select(e => new EventResponse
        {
            Id = e.Id,
            Title = e.Title,
            Date = e.Date,
            IsAllDay = e.IsAllDay,
            StartTime = e.StartTime,
            EndTime = e.EndTime,
            Color = e.Color.Value
        }).ToList();

        return Result<List<EventResponse>>.Success(response);
    }
}
