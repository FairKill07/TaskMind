using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Events.DTOs;

namespace TaskMind.Application.Features.Events.Commands.CreateEvent;

public record CreateEventCommand(CreateEventRequest Request) : IRequest<Result<EventResponse>>;
