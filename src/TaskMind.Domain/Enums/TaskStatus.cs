namespace TaskMind.Domain.Enums;

public enum TaskStatus
{
    Todo,
    InProgress,
    Done,
    // Appended last so existing numeric status values in the database and API stay unchanged.
    Review
}
