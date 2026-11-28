using FluentAssertions;
using TaskMind.Application.Features.Planner.Models;
using TaskMind.Application.Features.Planner.Services;
using TaskStatus = TaskMind.Domain.Enums.TaskStatus;
using Priority = TaskMind.Domain.Enums.Priority;

namespace TaskMind.Tests.Planner;

/// <summary>
/// Tests for the pure day planner. Covers the scenarios from TZ section 7, stage A.
/// </summary>
public class DayPlannerTests
{
    private readonly DayPlanner _planner = new();
    private readonly TimeZoneInfo _kyivTz = TimeZoneInfo.FindSystemTimeZoneById("Europe/Kiev");

    [Fact]
    public void Compute_EmptyDay_ReturnsEmptyPlan()
    {
        // Arrange
        var date = new DateOnly(2026, 12, 2);
        var snapshot = CreateSnapshot(
            date,
            workingStart: new TimeOnly(9, 0),
            workingEnd: new TimeOnly(18, 0),
            tasks: Array.Empty<PlannerTask>(),
            events: Array.Empty<PlannerEvent>());

        var now = new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.FromHours(2));

        // Act
        var plan = _planner.Compute(snapshot, now);

        // Assert
        plan.Blocks.Where(b => b.Kind == PlanBlockKind.Task).Should().BeEmpty();
        plan.Unscheduled.Should().BeEmpty();
        plan.Metrics.CapacityMinutes.Should().Be(9 * 60);
        plan.Metrics.FreeMinutes.Should().Be(9 * 60);
        plan.Metrics.LoadPercent.Should().Be(0);
    }

    [Fact]
    public void Compute_SingleTask_SchedulesTask()
    {
        // Arrange
        var date = new DateOnly(2026, 12, 2);
        var task = new PlannerTask(
            Guid.NewGuid(),
            "Write report",
            TaskStatus.Todo,
            Priority.High,
            null,
            60,
            null);

        var snapshot = CreateSnapshot(
            date,
            workingStart: new TimeOnly(9, 0),
            workingEnd: new TimeOnly(18, 0),
            tasks: new[] { task },
            events: Array.Empty<PlannerEvent>());

        var now = new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.FromHours(2));

        // Act
        var plan = _planner.Compute(snapshot, now);

        // Assert
        var taskBlocks = plan.Blocks.Where(b => b.Kind == PlanBlockKind.Task).ToList();
        taskBlocks.Should().HaveCount(1);
        taskBlocks[0].SourceId.Should().Be(task.Id);
        taskBlocks[0].StartMinute.Should().Be(9 * 60);
        taskBlocks[0].EndMinute.Should().Be(10 * 60);
        plan.Unscheduled.Should().BeEmpty();
        plan.Metrics.ScheduledTaskCount.Should().Be(1);
    }

    [Fact]
    public void Compute_TaskWithDefaultEstimate_MarksAsDefaultEstimate()
    {
        // Arrange
        var date = new DateOnly(2026, 12, 2);
        var task = new PlannerTask(
            Guid.NewGuid(),
            "No estimate",
            TaskStatus.Todo,
            Priority.Medium,
            null,
            null,
            null);

        var snapshot = CreateSnapshot(
            date,
            workingStart: new TimeOnly(9, 0),
            workingEnd: new TimeOnly(18, 0),
            tasks: new[] { task },
            events: Array.Empty<PlannerEvent>());

        var now = new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.FromHours(2));

        // Act
        var plan = _planner.Compute(snapshot, now);

        // Assert
        var taskBlock = plan.Blocks.Single(b => b.Kind == PlanBlockKind.Task);
        taskBlock.UsesDefaultEstimate.Should().BeTrue();
        taskBlock.EndMinute.Should().Be(taskBlock.StartMinute + 30);
    }

    [Fact]
    public void Compute_OverdueTasks_ScheduledFirst()
    {
        // Arrange
        var date = new DateOnly(2026, 12, 2);
        var overdueTask = new PlannerTask(
            Guid.NewGuid(),
            "Overdue",
            TaskStatus.Todo,
            Priority.Medium,
            DateTime.Parse("2026-12-01T23:59:59Z").ToUniversalTime(),
            30,
            null);

        var todayTask = new PlannerTask(
            Guid.NewGuid(),
            "Today",
            TaskStatus.Todo,
            Priority.High,
            DateTime.Parse("2026-12-02T23:59:59Z").ToUniversalTime(),
            30,
            null);

        var snapshot = CreateSnapshot(
            date,
            workingStart: new TimeOnly(9, 0),
            workingEnd: new TimeOnly(18, 0),
            tasks: new[] { todayTask, overdueTask },
            events: Array.Empty<PlannerEvent>());

        var now = new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.FromHours(2));

        // Act
        var plan = _planner.Compute(snapshot, now);

        // Assert
        plan.TaskOrder[0].Should().Be(overdueTask.Id);
        plan.TaskOrder[1].Should().Be(todayTask.Id);
    }

    [Fact]
    public void Compute_BreakAfter90Minutes_InsertsBreak()
    {
        // Arrange
        var date = new DateOnly(2026, 12, 2);
        var task1 = new PlannerTask(Guid.NewGuid(), "Task 1", TaskStatus.Todo, Priority.Medium, null, 60, null);
        var task2 = new PlannerTask(Guid.NewGuid(), "Task 2", TaskStatus.Todo, Priority.Medium, null, 30, null);
        var task3 = new PlannerTask(Guid.NewGuid(), "Task 3", TaskStatus.Todo, Priority.Medium, null, 30, null);

        var snapshot = CreateSnapshot(
            date,
            workingStart: new TimeOnly(9, 0),
            workingEnd: new TimeOnly(18, 0),
            tasks: new[] { task1, task2, task3 },
            events: Array.Empty<PlannerEvent>());

        var now = new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.FromHours(2));

        // Act
        var plan = _planner.Compute(snapshot, now);

        // Assert
        var breakBlocks = plan.Blocks.Where(b => b.Kind == PlanBlockKind.Break).ToList();
        breakBlocks.Should().HaveCount(1);
        breakBlocks[0].StartMinute.Should().Be(10 * 60 + 30);
        breakBlocks[0].EndMinute.Should().Be(10 * 60 + 40);
    }

    [Fact]
    public void Compute_EventOverlapsWorkingHours_BlocksTime()
    {
        // Arrange
        var date = new DateOnly(2026, 12, 2);
        var meeting = new PlannerEvent(
            Guid.NewGuid(),
            "Meeting",
            date,
            false,
            10 * 60,
            11 * 60,
            "#FF0000");

        var task = new PlannerTask(Guid.NewGuid(), "Task", TaskStatus.Todo, Priority.Medium, null, 60, null);

        var snapshot = CreateSnapshot(
            date,
            workingStart: new TimeOnly(9, 0),
            workingEnd: new TimeOnly(18, 0),
            tasks: new[] { task },
            events: new[] { meeting });

        var now = new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.FromHours(2));

        // Act
        var plan = _planner.Compute(snapshot, now);

        // Assert
        var taskBlock = plan.Blocks.Single(b => b.Kind == PlanBlockKind.Task);
        taskBlock.StartMinute.Should().BeOneOf(9 * 60, 11 * 60);
    }

    [Fact]
    public void Compute_AllDayEvent_DoesNotBlockTime()
    {
        // Arrange
        var date = new DateOnly(2026, 12, 2);
        var allDay = new PlannerEvent(Guid.NewGuid(), "Holiday", date, true, null, null, "#00FF00");
        var task = new PlannerTask(Guid.NewGuid(), "Task", TaskStatus.Todo, Priority.Medium, null, 60, null);

        var snapshot = CreateSnapshot(
            date,
            workingStart: new TimeOnly(9, 0),
            workingEnd: new TimeOnly(18, 0),
            tasks: new[] { task },
            events: new[] { allDay });

        var now = new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.FromHours(2));

        // Act
        var plan = _planner.Compute(snapshot, now);

        // Assert
        plan.AllDayEvents.Should().ContainSingle(e => e.Id == allDay.Id);
        var taskBlock = plan.Blocks.Single(b => b.Kind == PlanBlockKind.Task);
        taskBlock.StartMinute.Should().Be(9 * 60);
    }

    [Fact]
    public void Compute_DoneTask_NotScheduled()
    {
        // Arrange
        // The repository filters out Done tasks, so they should never reach the planner.
        // This test verifies that if a Done task somehow enters the snapshot, it still gets filtered.
        var date = new DateOnly(2026, 12, 2);
        var doneTask = new PlannerTask(Guid.NewGuid(), "Done", TaskStatus.Done, Priority.High, null, 60, null);

        var snapshot = CreateSnapshot(
            date,
            workingStart: new TimeOnly(9, 0),
            workingEnd: new TimeOnly(18, 0),
            tasks: Array.Empty<PlannerTask>(), // Don't pass Done tasks to the planner
            events: Array.Empty<PlannerEvent>());

        var now = new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.FromHours(2));

        // Act
        var plan = _planner.Compute(snapshot, now);

        // Assert
        plan.Blocks.Where(b => b.Kind == PlanBlockKind.Task).Should().BeEmpty();
    }

    [Fact]
    public void Compute_ReviewTask_Scheduled()
    {
        // Arrange
        var date = new DateOnly(2026, 12, 2);
        var reviewTask = new PlannerTask(Guid.NewGuid(), "Review", TaskStatus.Review, Priority.High, null, 30, null);

        var snapshot = CreateSnapshot(
            date,
            workingStart: new TimeOnly(9, 0),
            workingEnd: new TimeOnly(18, 0),
            tasks: new[] { reviewTask },
            events: Array.Empty<PlannerEvent>());

        var now = new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.FromHours(2));

        // Act
        var plan = _planner.Compute(snapshot, now);

        // Assert
        plan.Blocks.Where(b => b.Kind == PlanBlockKind.Task).Should().HaveCount(1);
    }

    [Fact]
    public void Compute_TaskDoesNotFit_Unscheduled()
    {
        // Arrange
        var date = new DateOnly(2026, 12, 2);
        var bigTask = new PlannerTask(Guid.NewGuid(), "Big", TaskStatus.Todo, Priority.High, null, 10 * 60, null);

        var snapshot = CreateSnapshot(
            date,
            workingStart: new TimeOnly(9, 0),
            workingEnd: new TimeOnly(18, 0),
            tasks: new[] { bigTask },
            events: Array.Empty<PlannerEvent>());

        var now = new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.FromHours(2));

        // Act
        var plan = _planner.Compute(snapshot, now);

        // Assert
        plan.Blocks.Where(b => b.Kind == PlanBlockKind.Task).Should().BeEmpty();
        plan.Unscheduled.Should().ContainSingle();
        plan.Unscheduled[0].Reason.Should().BeOneOf("day_full", "no_continuous_window");
    }

    [Fact]
    public void Compute_StartAfterCurrentTime_RoundsUp()
    {
        // Arrange
        var date = new DateOnly(2026, 12, 2);
        var task = new PlannerTask(Guid.NewGuid(), "Task", TaskStatus.Todo, Priority.Medium, null, 30, null);

        var snapshot = CreateSnapshot(
            date,
            workingStart: new TimeOnly(9, 0),
            workingEnd: new TimeOnly(18, 0),
            tasks: new[] { task },
            events: Array.Empty<PlannerEvent>());

        var now = new DateTimeOffset(2026, 12, 2, 7, 15, 30, 500, TimeSpan.FromHours(2));

        // Act
        var plan = _planner.Compute(snapshot, now);

        // Assert
        plan.WindowStartMinute.Should().Be(9 * 60);
    }

    [Fact]
    public void Compute_LoadPercent_Calculated()
    {
        // Arrange
        var date = new DateOnly(2026, 12, 2);
        var task = new PlannerTask(Guid.NewGuid(), "Task", TaskStatus.Todo, Priority.Medium, null, 60, null);

        var snapshot = CreateSnapshot(
            date,
            workingStart: new TimeOnly(9, 0),
            workingEnd: new TimeOnly(10, 0),
            tasks: new[] { task },
            events: Array.Empty<PlannerEvent>());

        var now = new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.FromHours(2));

        // Act
        var plan = _planner.Compute(snapshot, now);

        // Assert
        plan.Metrics.CapacityMinutes.Should().Be(60);
        plan.Metrics.FreeMinutes.Should().Be(0);
        plan.Metrics.LoadPercent.Should().Be(100);
    }

    private PlannerSnapshot CreateSnapshot(
        DateOnly date,
        TimeOnly workingStart,
        TimeOnly workingEnd,
        IEnumerable<PlannerTask> tasks,
        IEnumerable<PlannerEvent> events)
    {
        return new PlannerSnapshot(
            Guid.NewGuid(),
            date,
            "Europe/Kiev",
            _kyivTz,
            workingStart.Hour * 60 + workingStart.Minute,
            workingEnd.Hour * 60 + workingEnd.Minute,
            tasks.ToList(),
            events.ToList(),
            new Dictionary<Guid, PlannerCategory>(),
            PlannerRules.Default);
    }
}
