using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Tasks.DTOs;

namespace TaskMind.Application.Features.Tasks.Commands.UpdateSubtask;

public record UpdateSubtaskCommand(Guid SubtaskId, UpdateSubtaskRequest Request) : IRequest<Result<SubtaskResponse>>;
