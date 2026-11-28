using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskMind.API.Services;

namespace TaskMind.API.Controllers;

[Authorize, ApiController, Route("api/v1/planner/scheduling")]
public class PlannerSchedulingController(PlannerScheduling scheduling) : ControllerBase
{
    [HttpPost("preview")]
    public async Task<IActionResult> Preview(PlannerScheduling.Request request, CancellationToken ct)
    {
        try { return Ok(await scheduling.Preview(request, ct)); }
        catch (PlannerScheduling.Failure ex) { return StatusCode(ex.Status); }
    }

    [HttpPost("apply")]
    public async Task<IActionResult> Apply(PlannerScheduling.Proposal proposal, CancellationToken ct)
    {
        try { await scheduling.Apply(proposal, ct); return NoContent(); }
        catch (PlannerScheduling.Failure ex) { return StatusCode(ex.Status); }
    }
}
