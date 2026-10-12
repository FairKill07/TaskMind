namespace TaskMind.Domain.ValueObjects;

public sealed class Color : IEquatable<Color>
{
    private static readonly HashSet<string> ValidColors = new(StringComparer.OrdinalIgnoreCase)
    {
        "Blue", "Green", "Red", "Yellow", "Purple", 
        "Pink", "Indigo", "Teal", "Orange", "Gray"
    };

    public string Value { get; private set; } = string.Empty;

    // Приватный конструктор для EF Core
    private Color()
    {
    }

    private Color(string value)
    {
        Value = value;
    }

    public static Color Create(string color)
    {
        if (string.IsNullOrWhiteSpace(color))
            throw new ArgumentException("Color cannot be empty", nameof(color));

        var normalized = char.ToUpper(color[0]) + color.Substring(1).ToLower();

        if (!ValidColors.Contains(normalized))
            throw new ArgumentException($"Invalid color. Allowed values: {string.Join(", ", ValidColors)}", nameof(color));

        return new Color(normalized);
    }

    public static IReadOnlyCollection<string> GetValidColors() => ValidColors.ToList().AsReadOnly();

    public bool Equals(Color? other)
    {
        if (other is null) return false;
        return Value.Equals(other.Value, StringComparison.OrdinalIgnoreCase);
    }

    public override bool Equals(object? obj) => obj is Color color && Equals(color);

    public override int GetHashCode() => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    public override string ToString() => Value;

    public static implicit operator string(Color color) => color.Value;
}
