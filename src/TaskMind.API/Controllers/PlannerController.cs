using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskMind.Application.Common;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Planner.Commands.RunAssistant;
using TaskMind.Application.Features.Planner.DTOs;
using TaskMind.Application.Features.Planner.Queries.GetDayPlan;
using TaskMind.Infrastructure.Services;

namespace TaskMind.API.Controllers;

[ApiController]
[Route("api/v1/planner")]
[Authorize]
[Produces("application/json")]
public class PlannerController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUserService;
    private readonly PlannerRateLimiter _rateLimiter;

    public PlannerController(
        IMediator mediator,
        ICurrentUserService currentUserService,
        PlannerRateLimiter rateLimiter)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
        _rateLimiter = rateLimiter;
    }

    /// <summary>
    /// Get the day plan for a specific date and time zone.
    /// </summary>
    /// <param name="date">The date to plan (YYYY-MM-DD). Defaults to today in the specified time zone.</param>
    /// <param name="timeZone">IANA time zone identifier (e.g., Europe/Kyiv).</param>
    [HttpGet("day")]
    [ProducesResponseType(typeof(DayPlanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetDayPlan(
        [FromQuery] DateOnly? date,
        [FromQuery] string? timeZone)
    {
        var result = await _mediator.Send(new GetDayPlanQuery(date, timeZone));

        if (result.IsFailure)
        {
            return MapError(result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Run the planner assistant to analyze or suggest changes to the day plan.
    /// </summary>
    [HttpPost("assistant")]
    [ProducesResponseType(typeof(AssistantResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status502BadGateway)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status504GatewayTimeout)]
    public async Task<IActionResult> RunAssistant([FromBody] PlanAssistantRequest request)
    {
        var userId = _currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return MapError(Error.PlannerUnauthorized());
        }

        var (allowed, retryAfter) = _rateLimiter.CheckLimit(userId, maxRequestsPerMinute: 5);
        if (!allowed)
        {
            var problemDetails = new ProblemDetails
            {
                Type = "https://taskmind.com/errors/rate_limited",
                Title = "Rate Limited",
                Detail = "The AI request rate limit was exceeded.",
                Status = StatusCodes.Status429TooManyRequests,
                Instance = HttpContext.Request.Path
            };

            HttpContext.Response.Headers.Append("Retry-After", retryAfter.ToString());
            return StatusCode(StatusCodes.Status429TooManyRequests, problemDetails);
        }

        var result = await _mediator.Send(new RunPlannerAssistantCommand(request));

        if (result.IsFailure)
        {
            return MapError(result.Error);
        }

        return Ok(result.Value);
    }

    private IActionResult MapError(Error error)
    {
        var problemDetails = new ProblemDetails
        {
            Type = $"https://taskmind.com/errors/{error.Code}",
            Title = MapTitle(error.Code),
            Detail = error.Message,
            Instance = HttpContext.Request.Path
        };

        var statusCode = error.Code switch
        {
            "invalid_request" => StatusCodes.Status400BadRequest,
            "unauthorized" => StatusCodes.Status401Unauthorized,
            "plan_stale" => StatusCodes.Status409Conflict,
            "rate_limited" => StatusCodes.Status429TooManyRequests,
            "invalid_ai_response" or "ai_provider_error" => StatusCodes.Status502BadGateway,
            "ai_unavailable" => StatusCodes.Status503ServiceUnavailable,
            "ai_timeout" => StatusCodes.Status504GatewayTimeout,
            _ => StatusCodes.Status500InternalServerError
        };

        problemDetails.Status = statusCode;

        if (error.Code == "rate_limited")
        {
            HttpContext.Response.Headers.Append("Retry-After", "60");
        }

        return StatusCode(statusCode, problemDetails);
    }

    private static string MapTitle(string code) => code switch
    {
        "invalid_request" => "Invalid Request",
        "unauthorized" => "Unauthorized",
        "plan_stale" => "Plan Stale",
        "rate_limited" => "Rate Limited",
        "invalid_ai_response" => "Invalid AI Response",
        "ai_provider_error" => "AI Provider Error",
        "ai_unavailable" => "AI Unavailable",
        "ai_timeout" => "AI Timeout",
        _ => "Internal Error"
    };
}
