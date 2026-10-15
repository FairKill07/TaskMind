namespace TaskMind.Application.Features.Dashboard.DTOs;

public class DashboardSummaryResponse
{
    public TasksSummary Tasks { get; set; } = new();
    public List<UpcomingEventDto> UpcomingEvents { get; set; } = new();
    public List<TodayTaskDto> TodayTasks { get; set; } = new();
}

public class TasksSummary
{
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int InProgressTasks { get; set; }
    public int OverdueTasks { get; set; }
    public int TodoTasks { get; set; }
    public decimal CompletionRate { get; set; }
}

public class UpcomingEventDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public bool IsAllDay { get; set; }
    public TimeOnly? StartTime { get; set; }
    public TimeOnly? EndTime { get; set; }
    public string Color { get; set; } = string.Empty;
}

public class TodayTaskDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string? CategoryName { get; set; }
    public string? CategoryColor { get; set; }
}
