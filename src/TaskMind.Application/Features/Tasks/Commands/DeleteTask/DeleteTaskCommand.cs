using MediatR;
using TaskMind.Application.Common;

namespace TaskMind.Application.Features.Tasks.Commands.DeleteTask;

public record DeleteTaskCommand(Guid TaskId) : IRequest<Result<bool>>;
