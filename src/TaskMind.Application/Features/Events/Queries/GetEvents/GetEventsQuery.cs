using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Events.DTOs;

namespace TaskMind.Application.Features.Events.Queries.GetEvents;

public record GetEventsQuery(DateOnly StartDate, DateOnly EndDate) : IRequest<Result<List<EventResponse>>>;
