using MediatR;
using TaskMind.Application.Common;

namespace TaskMind.Application.Features.Events.Commands.DeleteEvent;

public record DeleteEventCommand(Guid EventId) : IRequest<Result<bool>>;
