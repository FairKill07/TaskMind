using TaskMind.Domain.Common;
using TaskMind.Domain.Enums;

namespace TaskMind.Domain.Entities;

public class Task : BaseEntity
{
    private readonly List<Subtask> _subtasks = new();
    private readonly List<Tag> _tags = new();

    public Guid UserId { get; private set; }
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public Enums.TaskStatus Status { get; private set; }
    public Priority Priority { get; private set; }
    public Guid? CategoryId { get; private set; }
    public DateTime? DueAt { get; private set; }
    public DateOnly? PlannedDate { get; private set; }
    public TimeOnly? PlannedStart { get; private set; }

    public void Schedule(DateOnly date, TimeOnly start)
    {
        PlannedDate = date;
        PlannedStart = start;
        UpdatedAt = DateTime.UtcNow;
    }
    public int? EstimatedTimeMinutes { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    public IReadOnlyCollection<Subtask> Subtasks => _subtasks.AsReadOnly();
    public IReadOnlyCollection<Tag> Tags => _tags.AsReadOnly();

    private Task() { }

    public Task(
        Guid userId,
        string title,
        string? description = null,
        Priority priority = Priority.Medium,
        Guid? categoryId = null,
        DateTime? dueAt = null,
        int? estimatedTimeMinutes = null)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty", nameof(userId));

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Task title cannot be empty", nameof(title));

        if (estimatedTimeMinutes.HasValue && estimatedTimeMinutes.Value <= 0)
            throw new ArgumentException("Estimated time must be greater than 0", nameof(estimatedTimeMinutes));

        UserId = userId;
        Title = title;
        Description = description;
        Status = Enums.TaskStatus.Todo;
        Priority = priority;
        CategoryId = categoryId;
        DueAt = dueAt;
        EstimatedTimeMinutes = estimatedTimeMinutes;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Update(
        string title,
        string? description,
        Priority priority,
        Guid? categoryId,
        DateTime? dueAt,
        int? estimatedTimeMinutes)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Task title cannot be empty", nameof(title));

        if (estimatedTimeMinutes.HasValue && estimatedTimeMinutes.Value <= 0)
            throw new ArgumentException("Estimated time must be greater than 0", nameof(estimatedTimeMinutes));

        Title = title;
        Description = description;
        Priority = priority;
        CategoryId = categoryId;
        DueAt = dueAt;
        EstimatedTimeMinutes = estimatedTimeMinutes;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStatus(Enums.TaskStatus newStatus)
    {
        if (Status == newStatus)
            return;

        var previousStatus = Status;
        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;

        if (newStatus == Enums.TaskStatus.Done && previousStatus != Enums.TaskStatus.Done)
        {
            CompletedAt = DateTime.UtcNow;
        }
        else if (newStatus != Enums.TaskStatus.Done && previousStatus == Enums.TaskStatus.Done)
        {
            CompletedAt = null;
        }
    }

    public void AddSubtask(Subtask subtask)
    {
        if (subtask == null)
            throw new ArgumentNullException(nameof(subtask));

        _subtasks.Add(subtask);
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveSubtask(Subtask subtask)
    {
        if (subtask == null)
            throw new ArgumentNullException(nameof(subtask));

        _subtasks.Remove(subtask);
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddTag(Tag tag)
    {
        if (tag == null)
            throw new ArgumentNullException(nameof(tag));

        if (_tags.Any(t => t.Id == tag.Id))
            return;

        _tags.Add(tag);
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveTag(Tag tag)
    {
        if (tag == null)
            throw new ArgumentNullException(nameof(tag));

        _tags.Remove(tag);
        UpdatedAt = DateTime.UtcNow;
    }

    public void ClearTags()
    {
        _tags.Clear();
        UpdatedAt = DateTime.UtcNow;
    }

    public int CalculateProgressPercent()
    {
        if (!_subtasks.Any())
            return Status == Enums.TaskStatus.Done ? 100 : 0;

        var completedCount = _subtasks.Count(s => s.IsCompleted);
        return (int)Math.Round((double)completedCount / _subtasks.Count * 100);
    }

    public bool IsOverdue(DateTime currentTime)
    {
        return DueAt.HasValue && DueAt.Value < currentTime && Status != Enums.TaskStatus.Done;
    }
}
