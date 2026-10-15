using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskMind.Application.Features.Events.Commands.CreateEvent;
using TaskMind.Application.Features.Events.Commands.DeleteEvent;
using TaskMind.Application.Features.Events.Commands.UpdateEvent;
using TaskMind.Application.Features.Events.DTOs;
using TaskMind.Application.Features.Events.Queries.GetEvents;

namespace TaskMind.API.Controllers;

[ApiController]
[Route("api/v1/events")]
[Authorize]
[Produces("application/json")]
public class EventsController : ControllerBase
{
    private readonly IMediator _mediator;

    public EventsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get events within a date range
    /// </summary>
    /// <param name="startDate">Start date (format: YYYY-MM-DD)</param>
    /// <param name="endDate">End date (format: YYYY-MM-DD)</param>
    [HttpGet]
    [ProducesResponseType(typeof(List<EventResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetEvents(
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate)
    {
        var result = await _mediator.Send(new GetEventsQuery(startDate, endDate));

        if (result.IsFailure)
        {
            return Unauthorized(new { error = result.Error.Message });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Create a new event
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(EventResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateEvent([FromBody] CreateEventRequest request)
    {
        var result = await _mediator.Send(new CreateEventCommand(request));

        if (result.IsFailure)
        {
            return BadRequest(new { error = result.Error.Message });
        }

        return CreatedAtAction(
            nameof(GetEvents),
            new { startDate = result.Value.Date, endDate = result.Value.Date },
            result.Value
        );
    }

    /// <summary>
    /// Update an existing event
    /// </summary>
    /// <param name="id">Event ID</param>
    [HttpPatch("{id}")]
    [ProducesResponseType(typeof(EventResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateEvent(
        Guid id,
        [FromBody] UpdateEventRequest request)
    {
        var result = await _mediator.Send(new UpdateEventCommand(id, request));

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
    /// Delete an event
    /// </summary>
    /// <param name="id">Event ID</param>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteEvent(Guid id)
    {
        var result = await _mediator.Send(new DeleteEventCommand(id));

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
