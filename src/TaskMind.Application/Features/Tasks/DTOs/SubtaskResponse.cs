namespace TaskMind.Application.Features.Tasks.DTOs;

public class SubtaskResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public int Position { get; set; }
}
