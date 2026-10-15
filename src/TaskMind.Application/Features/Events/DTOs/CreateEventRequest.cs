namespace TaskMind.Application.Features.Events.DTOs;

public class CreateEventRequest
{
    public string Title { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public bool IsAllDay { get; set; }
    public TimeOnly? StartTime { get; set; }
    public TimeOnly? EndTime { get; set; }
    public string Color { get; set; } = "#3B82F6";
}
