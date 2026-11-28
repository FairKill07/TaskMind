using Microsoft.AspNetCore.Mvc;
using TaskMind.Infrastructure.Persistence;

namespace TaskMind.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class HealthController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;

    public HealthController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "healthy",
            timestamp = DateTime.UtcNow,
            version = "1.0.0",
            environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"
        });
    }

    [HttpGet("db")]
    public async Task<IActionResult> GetDatabase()
    {
        try
        {
            var canConnect = await _dbContext.Database.CanConnectAsync();
            
            return Ok(new
            {
                database = canConnect ? "connected" : "disconnected",
                timestamp = DateTime.UtcNow,
                status = canConnect ? "healthy" : "unhealthy"
            });
        }
        catch (Exception ex)
        {
            return StatusCode(503, new
            {
                database = "error",
                timestamp = DateTime.UtcNow,
                status = "unhealthy",
                error = ex.Message
            });
        }
    }
}
