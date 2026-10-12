using TaskMind.Domain.Common;
using TaskMind.Domain.ValueObjects;

namespace TaskMind.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; private set; }
    public Color Color { get; private set; }

    private Category() { }

    public Category(string name, Color color)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name cannot be empty", nameof(name));

        Name = name;
        Color = color;
    }
}
