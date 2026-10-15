using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Events.DTOs;

namespace TaskMind.Application.Features.Events.Commands.UpdateEvent;

public record UpdateEventCommand(Guid EventId, UpdateEventRequest Request) : IRequest<Result<EventResponse>>;
