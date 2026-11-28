using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Tasks.DTOs;

namespace TaskMind.Application.Features.Tasks.Commands.CreateTask;

public record CreateTaskCommand(CreateTaskRequest Request) : IRequest<Result<TaskResponse>>;
