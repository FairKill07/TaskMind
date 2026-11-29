using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskMind.Application.Features.Analytics.Queries.GetByCategory;
using TaskMind.Application.Features.Analytics.Queries.GetCompletionChart;
using TaskMind.Application.Features.Analytics.Queries.GetDailyLoad;
using TaskMind.Application.Features.Analytics.Queries.GetOverview;
using TaskMind.Application.Features.Analytics.Queries.GetSummary;

namespace TaskMind.API.Controllers;

[ApiController]
[Route("api/v1/analytics")]
[Authorize]
[Produces("application/json")]
public class AnalyticsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AnalyticsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get one consistent analytics snapshot: the last seven days of results
    /// and the next seven days of planned load.
    /// </summary>
    /// <param name="timeZone">IANA time zone identifier (e.g., Europe/Kyiv).</param>
    /// <param name="now">Current time for calculations (default: server time).</param>
    [HttpGet("overview")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetOverview(
        [FromQuery] string? timeZone = null,
        [FromQuery] DateTime? now = null)
    {
        var result = await _mediator.Send(new GetAnalyticsOverviewQuery(timeZone, now));

        if (result.IsFailure)
        {
            return result.Error.Code == "invalid_request"
                ? BadRequest(new { error = result.Error.Message })
                : Unauthorized(new { error = result.Error.Message });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get analytics summary for a period
    /// </summary>
    /// <param name="period">Period: day, week, month, year (default: week)</param>
    /// <param name="now">Current time for calculations (default: server time)</param>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetSummary(
        [FromQuery] string period = "week",
        [FromQuery] DateTime? now = null)
    {
        var result = await _mediator.Send(new GetAnalyticsSummaryQuery(period, now));

        if (result.IsFailure)
        {
            return Unauthorized(new { error = result.Error.Message });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get completion chart data (created vs completed tasks)
    /// </summary>
    /// <param name="period">Period: day, week, month, year (default: week)</param>
    /// <param name="now">Current time for calculations (default: server time)</param>
    [HttpGet("completion-chart")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetCompletionChart(
        [FromQuery] string period = "week",
        [FromQuery] DateTime? now = null)
    {
        var result = await _mediator.Send(new GetCompletionChartQuery(period, now));

        if (result.IsFailure)
        {
            return Unauthorized(new { error = result.Error.Message });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get daily load chart (workload percentage by day)
    /// </summary>
    /// <param name="period">Period: day, week, month, year (default: week)</param>
    /// <param name="now">Current time for calculations (default: server time)</param>
    [HttpGet("daily-load")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetDailyLoad(
        [FromQuery] string period = "week",
        [FromQuery] DateTime? now = null)
    {
        var result = await _mediator.Send(new GetDailyLoadQuery(period, now));

        if (result.IsFailure)
        {
            return Unauthorized(new { error = result.Error.Message });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get analytics by category (tasks distribution)
    /// </summary>
    /// <param name="period">Period: day, week, month, year (default: week)</param>
    /// <param name="now">Current time for calculations (default: server time)</param>
    [HttpGet("by-category")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetByCategory(
        [FromQuery] string period = "week",
        [FromQuery] DateTime? now = null)
    {
        var result = await _mediator.Send(new GetByCategoryQuery(period, now));

        if (result.IsFailure)
        {
            return Unauthorized(new { error = result.Error.Message });
        }

        return Ok(result.Value);
    }
}
