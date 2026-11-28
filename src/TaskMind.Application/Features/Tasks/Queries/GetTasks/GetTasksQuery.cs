using MediatR;
using TaskMind.Application.Common;
using TaskMind.Application.Features.Tasks.DTOs;
using TaskMind.Domain.Enums;

namespace TaskMind.Application.Features.Tasks.Queries.GetTasks;

public record GetTasksQuery(
    Domain.Enums.TaskStatus? Status = null,
    Priority? Priority = null,
    Guid? CategoryId = null,
    string? Tag = null,
    bool? IsOverdue = null,
    string? Search = null,
    string? SortBy = "dueAt",
    DateTime? Now = null
) : IRequest<Result<List<TaskResponse>>>;
