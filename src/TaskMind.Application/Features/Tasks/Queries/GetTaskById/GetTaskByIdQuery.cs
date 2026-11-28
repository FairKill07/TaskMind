using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Tasks.DTOs;

namespace TaskMind.Application.Features.Tasks.Queries.GetTaskById;

public record GetTaskByIdQuery(Guid TaskId, DateTime? Now = null) : IRequest<Result<TaskResponse>>;
