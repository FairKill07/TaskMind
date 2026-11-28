using TaskMind.Domain.Common;

namespace TaskMind.Domain.Entities;

public class Subtask : BaseEntity
{
    public Guid TaskId { get; private set; }
    public string Title { get; private set; }
    public bool IsCompleted { get; private set; }
    public int Position { get; private set; }

    private Subtask() { }

    public Subtask(Guid taskId, string title, int position)
    {
        if (taskId == Guid.Empty)
            throw new ArgumentException("Task ID cannot be empty", nameof(taskId));

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Subtask title cannot be empty", nameof(title));

        if (position < 0)
            throw new ArgumentException("Position cannot be negative", nameof(position));

        TaskId = taskId;
        Title = title;
        Position = position;
        IsCompleted = false;
    }

    public void Update(string title, bool isCompleted, int position)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Subtask title cannot be empty", nameof(title));

        if (position < 0)
            throw new ArgumentException("Position cannot be negative", nameof(position));

        Title = title;
        IsCompleted = isCompleted;
        Position = position;
    }

    public void ToggleCompletion()
    {
        IsCompleted = !IsCompleted;
    }
}
