namespace TaskMind.Domain.ValueObjects;

public sealed class Color : IEquatable<Color>
{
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

        // Validate hex color format (#RRGGBB)
        if (!System.Text.RegularExpressions.Regex.IsMatch(color, "^#[0-9A-Fa-f]{6}$"))
            throw new ArgumentException("Color must be a valid hex color (e.g., #3B82F6)", nameof(color));

        return new Color(color.ToUpper());
    }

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
