using TaskMind.Domain.Common;

namespace TaskMind.Domain.Entities;

public class Tag : BaseEntity
{
    public Guid UserId { get; private set; }
    public string Name { get; private set; }

    private Tag() { }

    public Tag(Guid userId, string name)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty", nameof(userId));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tag name cannot be empty", nameof(name));

        UserId = userId;
        Name = name.Trim();
    }
}
