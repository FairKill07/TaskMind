using TaskMind.Domain.Common;
using TaskMind.Domain.Enums;
using TaskMind.Domain.ValueObjects;

namespace TaskMind.Domain.Entities;

public class AppearanceSettings : BaseEntity
{
    public Guid UserId { get; private set; }
    public Theme Theme { get; private set; }
    public Color AccentColor { get; private set; }

    private AppearanceSettings() { }

    public AppearanceSettings(Guid userId, Theme theme, Color accentColor)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty", nameof(userId));

        Id = userId;
        UserId = userId;
        Theme = theme;
        AccentColor = accentColor;
    }

    public AppearanceSettings(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty", nameof(userId));

        Id = userId;
        UserId = userId;
        Theme = Theme.System;
        AccentColor = Color.Create("Blue");
    }

    public void Update(Theme theme, Color accentColor)
    {
        Theme = theme;
        AccentColor = accentColor;
    }

    public void UpdateTheme(Theme theme)
    {
        Theme = theme;
    }

    public void UpdateAccentColor(Color accentColor)
    {
        AccentColor = accentColor;
    }
}
