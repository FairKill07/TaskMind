using Microsoft.AspNetCore.Mvc;

namespace TaskMind.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class HealthController : ControllerBase
{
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
    public IActionResult GetDatabase()
    {
        // TODO: Добавить проверку подключения к БД
        return Ok(new
        {
            database = "connected",
            timestamp = DateTime.UtcNow
        });
    }
}
