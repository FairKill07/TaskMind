using MediatR;
using TaskMind.Application.Common;

namespace TaskMind.Application.Features.Tasks.Commands.DeleteSubtask;

public record DeleteSubtaskCommand(Guid SubtaskId) : IRequest<Result<bool>>;
