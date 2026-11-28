using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Tasks.DTOs;

namespace TaskMind.Application.Features.Tasks.Commands.AddSubtask;

public record AddSubtaskCommand(Guid TaskId, CreateSubtaskRequest Request) : IRequest<Result<SubtaskResponse>>;
