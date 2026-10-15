using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Tasks.DTOs;

namespace TaskMind.Application.Features.Tasks.Commands.UpdateTask;

public record UpdateTaskCommand(Guid TaskId, UpdateTaskRequest Request) : IRequest<Result<TaskResponse>>;
