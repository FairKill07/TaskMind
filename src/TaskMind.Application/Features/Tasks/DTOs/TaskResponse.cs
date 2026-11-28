using TaskMind.Domain.Enums;

namespace TaskMind.Application.Features.Tasks.DTOs;

public class TaskResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Domain.Enums.TaskStatus Status { get; set; }
    public Priority Priority { get; set; }
    public Guid? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? CategoryColor { get; set; }
    public DateTime? DueAt { get; set; }
    public DateOnly? PlannedDate { get; set; }
    public TimeOnly? PlannedStart { get; set; }
    public int? EstimatedTimeMinutes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int ProgressPercent { get; set; }
    public bool IsOverdue { get; set; }
    public List<SubtaskResponse> Subtasks { get; set; } = new();
    public List<TaskTagResponse> Tags { get; set; } = new();
}
