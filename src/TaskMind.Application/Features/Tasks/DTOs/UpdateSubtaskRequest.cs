namespace TaskMind.Application.Features.Tasks.DTOs;

public class UpdateSubtaskRequest
{
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public int Position { get; set; }
}
