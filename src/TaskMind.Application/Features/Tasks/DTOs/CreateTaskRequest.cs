using TaskMind.Domain.Enums;

namespace TaskMind.Application.Features.Tasks.DTOs;

public class CreateTaskRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public Guid? CategoryId { get; set; }
    public DateTime? DueAt { get; set; }
    public int? EstimatedTimeMinutes { get; set; }
    public List<string> Tags { get; set; } = new();
}
