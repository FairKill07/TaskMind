using Microsoft.EntityFrameworkCore;
using TaskMind.Domain.Entities;
using TaskStatus = TaskMind.Domain.Enums.TaskStatus;
using Priority = TaskMind.Domain.Enums.Priority;
using TaskMind.Domain.ValueObjects;
using TaskMind.Infrastructure.Persistence;

namespace TaskMind.Tests.Infrastructure;

/// <summary>
/// Factory for in-memory test databases. Each database is isolated.
/// </summary>
public static class TestDbContextFactory
{
    public static ApplicationDbContext CreateInMemory()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite($"DataSource=:memory:")
            .Options;

        var context = new ApplicationDbContext(options);
        context.Database.OpenConnection();
        context.Database.EnsureCreated();

        return context;
    }

    public static User CreateTestUser(
        string fullName = "Test User",
        string email = "test@example.com",
        TimeOnly? workingStart = null,
        TimeOnly? workingEnd = null)
    {
        return new User(
            fullName,
            Email.Create(email),
            "hashed_password",
            workingStart ?? new TimeOnly(9, 0),
            workingEnd ?? new TimeOnly(18, 0));
    }

    public static Domain.Entities.Task CreateTestTask(
        Guid userId,
        string title,
        TaskStatus status = TaskStatus.Todo,
        Priority priority = Priority.Medium,
        DateTime? dueAt = null,
        int? estimatedTimeMinutes = null,
        Guid? categoryId = null)
    {
        return new Domain.Entities.Task(
            userId,
            title,
            null,
            priority,
            categoryId,
            dueAt,
            estimatedTimeMinutes);
    }

    public static Event CreateTestEvent(
        Guid userId,
        string title,
        DateOnly date,
        bool isAllDay,
        TimeOnly? startTime = null,
        TimeOnly? endTime = null,
        string color = "#3B82F6")
    {
        return new Event(
            userId,
            title,
            date,
            isAllDay,
            startTime,
            endTime,
            Color.Create(color));
    }

    public static Category CreateTestCategory(string name, string color = "#3B82F6")
    {
        return new Category(name, Color.Create(color));
    }
}
