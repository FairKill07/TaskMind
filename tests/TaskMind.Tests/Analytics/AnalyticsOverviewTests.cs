using FluentAssertions;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Analytics.Queries.GetOverview;
using TaskMind.Application.Features.Planner.Models;
using TaskMind.Application.Features.Planner.Services;
using TaskMind.Infrastructure.Persistence;
using TaskMind.Infrastructure.Repositories;
using TaskMind.Tests.Infrastructure;
using TaskStatus = TaskMind.Domain.Enums.TaskStatus;
using TaskEntity = TaskMind.Domain.Entities.Task;

namespace TaskMind.Tests.Analytics;

public class AnalyticsOverviewTests : IDisposable
{
    private static readonly DateTime Now = new(2026, 11, 29, 12, 0, 0, DateTimeKind.Utc);

    private readonly ApplicationDbContext _context;
    private readonly Guid _userId;
    private readonly GetAnalyticsOverviewQueryHandler _handler;

    public AnalyticsOverviewTests()
    {
        _context = TestDbContextFactory.CreateInMemory();

        var user = TestDbContextFactory.CreateTestUser(
            "Analytics User",
            "analytics@example.com",
            new TimeOnly(9, 0),
            new TimeOnly(18, 0));

        _userId = user.Id;
        _context.Users.Add(user);
        _context.SaveChanges();

        _handler = new GetAnalyticsOverviewQueryHandler(
            new TaskRepository(_context),
            new CategoryRepository(_context),
            new PlannerSnapshotProvider(new PlannerRepository(_context), PlannerRules.Default),
            new DayPlanner(),
            new TestCurrentUserService(_userId),
            new TestTimeProvider(new DateTimeOffset(Now, TimeSpan.Zero)));
    }

    [Fact]
    public async Task Overview_UsesCompletionDateAndUserLocalDay()
    {
        var work = TestDbContextFactory.CreateTestCategory("Work", "#22C55E");
        var personal = TestDbContextFactory.CreateTestCategory("Personal", "#3B82F6");
        _context.Categories.AddRange(work, personal);
        _context.SaveChanges();

        // Created before the window, completed inside it, edited afterwards.
        // The edit must not move the task to another day.
        var editedAfterCompletion = AddTask(
            "Write report", Utc(11, 20), Utc(11, 28, 12), TaskStatus.Done, 60, work.Id);

        AddTask("Review notes", Utc(11, 25), Utc(11, 27, 10), TaskStatus.Done, 30);

        AddTask("Send invoice", Utc(11, 26), null, TaskStatus.Todo, null, work.Id, Utc(11, 28, 10));

        AddTask("Plan sprint", Utc(11, 27), Utc(11, 29, 0, 30), TaskStatus.Done, 90, work.Id);

        AddTask("Book room", Utc(11, 29), null, TaskStatus.Todo, null, null, Utc(12, 1, 10));

        AddTask("Old task", Utc(11, 20), Utc(11, 26, 10), TaskStatus.Done, 30);

        AddTask("Call supplier", Utc(11, 25), Utc(11, 27, 11), TaskStatus.Done, null, personal.Id);

        var reopened = AddTask(
            "Reopened task", Utc(11, 25), Utc(11, 28, 9), TaskStatus.Done, null);

        // 22:30 UTC is already the next day in Kyiv (UTC+2 in winter).
        AddTask("Late completion", Utc(11, 25), Utc(11, 27, 22, 30), TaskStatus.Done, 45, work.Id);

        _context.SaveChanges();

        editedAfterCompletion.Update(
            editedAfterCompletion.Title,
            editedAfterCompletion.Description,
            editedAfterCompletion.Priority,
            editedAfterCompletion.CategoryId,
            editedAfterCompletion.DueAt,
            editedAfterCompletion.EstimatedTimeMinutes);
        SetTimestamps(editedAfterCompletion, Utc(11, 20), Utc(11, 28, 12), Utc(11, 29, 10));

        reopened.UpdateStatus(TaskStatus.Todo);
        SetTimestamps(reopened, Utc(11, 25), null, Utc(11, 29, 8));

        _context.SaveChanges();

        var result = await _handler.Handle(
            new GetAnalyticsOverviewQuery("Europe/Kyiv", null),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        var overview = result.Value;

        overview.Period.Start.Should().Be(new DateOnly(2026, 11, 23));
        overview.Period.End.Should().Be(new DateOnly(2026, 11, 29));
        overview.Period.ForecastEnd.Should().Be(new DateOnly(2026, 12, 5));

        overview.Summary.CreatedTasks.Should().Be(7);
        overview.Summary.CompletedCreatedTasks.Should().Be(4);
        overview.Summary.CompletionRate.Should().Be(57.1);
        overview.Summary.CompletedTasks.Should().Be(6);
        overview.Summary.CompletedWithEstimate.Should().Be(5);
        overview.Summary.AverageEstimatedMinutes.Should().Be(51);
        overview.Summary.OverdueTasks.Should().Be(1);

        overview.CompletionByDay.Should().BeEquivalentTo(new[]
        {
            new { Date = new DateOnly(2026, 11, 23), Completed = 0 },
            new { Date = new DateOnly(2026, 11, 24), Completed = 0 },
            new { Date = new DateOnly(2026, 11, 25), Completed = 0 },
            new { Date = new DateOnly(2026, 11, 26), Completed = 1 },
            new { Date = new DateOnly(2026, 11, 27), Completed = 2 },
            new { Date = new DateOnly(2026, 11, 28), Completed = 2 },
            new { Date = new DateOnly(2026, 11, 29), Completed = 1 }
        });

        overview.Categories.Should().BeEquivalentTo(new[]
        {
            new { Name = "Work", Count = 3, Percent = 50 },
            new { Name = "Uncategorized", Count = 2, Percent = 33 },
            new { Name = "Personal", Count = 1, Percent = 17 }
        }, options => options.ExcludingMissingMembers());

        overview.UpcomingLoad.Should().HaveCount(7);
        overview.UpcomingLoad[0].IsToday.Should().BeTrue();
        overview.UpcomingLoad[0].CapacityMinutes.Should().Be(240);
        overview.UpcomingLoad[0].BusyMinutes.Should().Be(0);
        overview.UpcomingLoad[2].Date.Should().Be(new DateOnly(2026, 12, 1));
        overview.UpcomingLoad[2].LoadPercent.Should().Be(6);
        overview.UpcomingLoad[2].BusyMinutes.Should().Be(30);
    }

    [Fact]
    public async Task Overview_EmptyAccountReturnsNullRatesAndSevenForecastDays()
    {
        var result = await _handler.Handle(
            new GetAnalyticsOverviewQuery("Europe/Kyiv", null),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Summary.CompletionRate.Should().BeNull();
        result.Value.Summary.AverageEstimatedMinutes.Should().BeNull();
        result.Value.Summary.CompletedTasks.Should().Be(0);
        result.Value.Categories.Should().BeEmpty();
        result.Value.CompletionByDay.Should().HaveCount(7);
        result.Value.UpcomingLoad.Should().HaveCount(7);
    }

    [Fact]
    public async Task Overview_RejectsUnknownTimeZone()
    {
        var result = await _handler.Handle(
            new GetAnalyticsOverviewQuery("Not/AZone", null),
            CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("invalid_request");
    }

    private TaskEntity AddTask(
        string title,
        DateTime createdAt,
        DateTime? completedAt,
        TaskStatus status,
        int? estimate = null,
        Guid? categoryId = null,
        DateTime? dueAt = null)
    {
        var task = new TaskEntity(_userId, title, null, Domain.Enums.Priority.Medium, categoryId, dueAt, estimate);
        if (status == TaskStatus.Done)
        {
            task.UpdateStatus(TaskStatus.Done);
        }

        _context.Tasks.Add(task);
        SetTimestamps(task, createdAt, completedAt, completedAt ?? createdAt);
        return task;
    }

    private void SetTimestamps(TaskEntity task, DateTime createdAt, DateTime? completedAt, DateTime updatedAt)
    {
        var entry = _context.Entry(task);
        entry.Property(t => t.CreatedAt).CurrentValue = createdAt;
        entry.Property(t => t.CompletedAt).CurrentValue = completedAt;
        entry.Property(t => t.UpdatedAt).CurrentValue = updatedAt;
    }

    private static DateTime Utc(int month, int day, int hour = 0, int minute = 0) =>
        new(2026, month, day, hour, minute, 0, DateTimeKind.Utc);

    public void Dispose() => _context.Dispose();

    private sealed class TestCurrentUserService : ICurrentUserService
    {
        public TestCurrentUserService(Guid userId)
        {
            UserId = userId;
            Email = "analytics@example.com";
        }

        public Guid UserId { get; }
        public string Email { get; }
    }

    private sealed class TestTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _fixedTime;

        public TestTimeProvider(DateTimeOffset fixedTime) => _fixedTime = fixedTime;

        public override DateTimeOffset GetUtcNow() => _fixedTime;
    }
}
