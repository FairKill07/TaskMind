namespace TaskMind.Infrastructure.Persistence;

public class AssistantThread
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Title { get; set; } = "New chat";
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

// A turn keeps the request and its reply together for cursor paging and safe retries.
public class AssistantTurn
{
    public long Id { get; set; }
    public Guid ThreadId { get; set; }
    public Guid UserId { get; set; }
    public Guid ClientMessageId { get; set; }
    public string Text { get; set; } = "";
    public string Reply { get; set; } = "";
    public DateOnly PlanDate { get; set; }
    public string TimeZone { get; set; } = "";
    public List<AssistantAction> Actions { get; set; } = new();
}

public class AssistantAction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public long TurnId { get; set; }
    public AssistantTurn Turn { get; set; } = null!;
    public string Kind { get; set; } = "";
    public string Status { get; set; } = "proposed";
    public string Payload { get; set; } = "";
    public Guid? TaskId { get; set; }
    public Guid? EventId { get; set; }
}
