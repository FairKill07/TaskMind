using TaskMind.Domain.Common;
using TaskMind.Domain.ValueObjects;

namespace TaskMind.Domain.Entities;

public class Event : BaseEntity
{
    public Guid UserId { get; private set; }
    public string Title { get; private set; }
    public DateOnly Date { get; private set; }
    public bool IsAllDay { get; private set; }
    public TimeOnly? StartTime { get; private set; }
    public TimeOnly? EndTime { get; private set; }
    public Color Color { get; private set; }

    private Event() { }

    public Event(
        Guid userId,
        string title,
        DateOnly date,
        bool isAllDay,
        TimeOnly? startTime,
        TimeOnly? endTime,
        Color color)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty", nameof(userId));

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Event title cannot be empty", nameof(title));

        if (!isAllDay)
        {
            if (!startTime.HasValue || !endTime.HasValue)
                throw new ArgumentException("Start time and end time are required for non-all-day events");

            if (endTime.Value <= startTime.Value)
                throw new ArgumentException("End time must be greater than start time");
        }

        UserId = userId;
        Title = title;
        Date = date;
        IsAllDay = isAllDay;
        StartTime = startTime;
        EndTime = endTime;
        Color = color;
    }

    public void Update(
        string title,
        DateOnly date,
        bool isAllDay,
        TimeOnly? startTime,
        TimeOnly? endTime,
        Color color)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Event title cannot be empty", nameof(title));

        if (!isAllDay)
        {
            if (!startTime.HasValue || !endTime.HasValue)
                throw new ArgumentException("Start time and end time are required for non-all-day events");

            if (endTime.Value <= startTime.Value)
                throw new ArgumentException("End time must be greater than start time");
        }

        Title = title;
        Date = date;
        IsAllDay = isAllDay;
        StartTime = startTime;
        EndTime = endTime;
        Color = color;
    }
}
