using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskMind.Application.Features.Tasks.Commands.AddSubtask;
using TaskMind.Application.Features.Tasks.Commands.CreateTask;
using TaskMind.Application.Features.Tasks.Commands.DeleteSubtask;
using TaskMind.Application.Features.Tasks.Commands.DeleteTask;
using TaskMind.Application.Features.Tasks.Commands.UpdateSubtask;
using TaskMind.Application.Features.Tasks.Commands.UpdateTask;
using TaskMind.Application.Features.Tasks.DTOs;
using TaskMind.Application.Features.Tasks.Queries.GetTaskById;
using TaskMind.Application.Features.Tasks.Queries.GetTasks;
using TaskMind.Domain.Enums;

namespace TaskMind.API.Controllers;

[ApiController]
[Route("api/v1/tasks")]
[Authorize]
[Produces("application/json")]
public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;

    public TasksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all tasks with optional filters and sorting
    /// </summary>
    /// <param name="status">Filter by task status (Todo, InProgress, Done, Review)</param>
    /// <param name="priority">Filter by priority (Low, Medium, High)</param>
    /// <param name="categoryId">Filter by category ID</param>
    /// <param name="tag">Filter by tag name</param>
    /// <param name="isOverdue">Filter overdue tasks (true/false)</param>
    /// <param name="search">Search in title and description</param>
    /// <param name="sortBy">Sort by: dueAt, priority, title, createdAt (default: dueAt)</param>
    /// <param name="now">Current time for overdue calculation (default: server time)</param>
    [HttpGet]
    [ProducesResponseType(typeof(List<TaskResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetTasks(
        [FromQuery] Domain.Enums.TaskStatus? status = null,
        [FromQuery] Priority? priority = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] string? tag = null,
        [FromQuery] bool? isOverdue = null,
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = "dueAt",
        [FromQuery] DateTime? now = null)
    {
        var result = await _mediator.Send(new GetTasksQuery(
            status,
            priority,
            categoryId,
            tag,
            isOverdue,
            search,
            sortBy,
            now
        ));

        if (result.IsFailure)
        {
            return Unauthorized(new { error = result.Error });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get task by ID with full details
    /// </summary>
    /// <param name="id">Task ID</param>
    /// <param name="now">Current time for overdue calculation (default: server time)</param>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTaskById(
        Guid id,
        [FromQuery] DateTime? now = null)
    {
        var result = await _mediator.Send(new GetTaskByIdQuery(id, now));

        if (result.IsFailure)
        {
            if (result.Error.Code == "NotFound")
            {
                return NotFound(new { error = result.Error.Message });
            }
            return Unauthorized(new { error = result.Error.Message });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Create a new task
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest request)
    {
        var result = await _mediator.Send(new CreateTaskCommand(request));

        if (result.IsFailure)
        {
            return BadRequest(new { error = result.Error });
        }

        return CreatedAtAction(
            nameof(GetTaskById),
            new { id = result.Value.Id },
            result.Value
        );
    }

    /// <summary>
    /// Update an existing task
    /// </summary>
    /// <param name="id">Task ID</param>
    [HttpPatch("{id}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTask(
        Guid id,
        [FromBody] UpdateTaskRequest request)
    {
        var result = await _mediator.Send(new UpdateTaskCommand(id, request));

        if (result.IsFailure)
        {
            if (result.Error.Code == "NotFound")
            {
                return NotFound(new { error = result.Error.Message });
            }
            if (result.Error.Code == "Forbidden")
            {
                return Forbid();
            }
            return BadRequest(new { error = result.Error.Message });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Delete a task
    /// </summary>
    /// <param name="id">Task ID</param>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask(Guid id)
    {
        var result = await _mediator.Send(new DeleteTaskCommand(id));

        if (result.IsFailure)
        {
            if (result.Error.Code == "NotFound")
            {
                return NotFound(new { error = result.Error.Message });
            }
            if (result.Error.Code == "Forbidden")
            {
                return Forbid();
            }
            return BadRequest(new { error = result.Error.Message });
        }

        return NoContent();
    }

    /// <summary>
    /// Add a subtask to a task
    /// </summary>
    /// <param name="id">Task ID</param>
    [HttpPost("{id}/subtasks")]
    [ProducesResponseType(typeof(SubtaskResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddSubtask(
        Guid id,
        [FromBody] CreateSubtaskRequest request)
    {
        var result = await _mediator.Send(new AddSubtaskCommand(id, request));

        if (result.IsFailure)
        {
            if (result.Error.Code == "NotFound")
            {
                return NotFound(new { error = result.Error.Message });
            }
            if (result.Error.Code == "Forbidden")
            {
                return Forbid();
            }
            return BadRequest(new { error = result.Error.Message });
        }

        return CreatedAtAction(
            nameof(GetTaskById),
            new { id },
            result.Value
        );
    }

    /// <summary>
    /// Update a subtask
    /// </summary>
    /// <param name="id">Subtask ID</param>
    [HttpPatch("subtasks/{id}")]
    [ProducesResponseType(typeof(SubtaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateSubtask(
        Guid id,
        [FromBody] UpdateSubtaskRequest request)
    {
        var result = await _mediator.Send(new UpdateSubtaskCommand(id, request));

        if (result.IsFailure)
        {
            if (result.Error.Code == "NotFound")
            {
                return NotFound(new { error = result.Error.Message });
            }
            if (result.Error.Code == "Forbidden")
            {
                return Forbid();
            }
            return BadRequest(new { error = result.Error.Message });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Delete a subtask
    /// </summary>
    /// <param name="id">Subtask ID</param>
    [HttpDelete("subtasks/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSubtask(Guid id)
    {
        var result = await _mediator.Send(new DeleteSubtaskCommand(id));

        if (result.IsFailure)
        {
            if (result.Error.Code == "NotFound")
            {
                return NotFound(new { error = result.Error.Message });
            }
            if (result.Error.Code == "Forbidden")
            {
                return Forbid();
            }
            return BadRequest(new { error = result.Error.Message });
        }

        return NoContent();
    }
}
