using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Application.Features.Planner.Abstractions;
using TaskMind.Application.Features.Planner.Assistant;
using TaskMind.Application.Features.Planner.Commands.RunAssistant;
using TaskMind.Application.Features.Planner.DTOs;
using TaskMind.Application.Features.Planner.Models;
using TaskMind.Application.Features.Planner.Queries.GetDayPlan;
using TaskMind.Application.Features.Planner.Services;
using TaskMind.Domain.Enums;
using TaskMind.Domain.ValueObjects;
using TaskMind.Infrastructure.AI;
using TaskMind.Infrastructure.Persistence;
using TaskMind.Infrastructure.Repositories;
using TaskMind.Infrastructure.Services;
using TaskMind.Tests.Infrastructure;
using TaskStatus = TaskMind.Domain.Enums.TaskStatus;
using Priority = TaskMind.Domain.Enums.Priority;

namespace TaskMind.Tests.Planner;

/// <summary>
/// Integration tests for the planner assistant. Covers stages B and C from the TZ.
/// </summary>
public class PlannerAssistantIntegrationTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly GetDayPlanQueryHandler _getDayPlanHandler;
    private readonly RunPlannerAssistantCommandHandler _assistantHandler;
    private readonly Guid _userId;

    public PlannerAssistantIntegrationTests()
    {
        _context = TestDbContextFactory.CreateInMemory();
        
        var user = TestDbContextFactory.CreateTestUser(
            "Test User",
            "test@example.com",
            new TimeOnly(9, 0),
            new TimeOnly(18, 0));
        
        _userId = user.Id;
        _context.Users.Add(user);
        _context.SaveChanges();

        var plannerRepo = new PlannerRepository(_context);
        var snapshotProvider = new PlannerSnapshotProvider(plannerRepo, PlannerRules.Default);
        var dayPlanner = new DayPlanner();
        var currentUserService = new TestCurrentUserService(_userId);
        var timeProvider = new TestTimeProvider(new DateTimeOffset(2026, 12, 2, 8, 0, 0, TimeSpan.FromHours(2)));

        _getDayPlanHandler = new GetDayPlanQueryHandler(
            currentUserService,
            snapshotProvider,
            dayPlanner,
            timeProvider);

        var mockAiClient = new MockAiClient();
        var validator = new PlanValidator();
        var coalescer = new PlannerAiRequestCoalescer();
        var requestContext = new TestRequestContext();
        var logger = new TestLogger<PlannerAssistant>();
        
        var assistant = new PlannerAssistant(
            dayPlanner,
            validator,
            mockAiClient,
            coalescer,
            requestContext,
            timeProvider,
            logger);

        _assistantHandler = new RunPlannerAssistantCommandHandler(
            currentUserService,
            snapshotProvider,
            dayPlanner,
            assistant,
            timeProvider);
    }

    [Fact]
    public async Task Analyze_WithTasks_ReturnsAnalysis()
    {
        // Arrange
        var task1 = TestDbContextFactory.CreateTestTask(
            _userId,
            "High priority task",
            TaskStatus.Todo,
            Priority.High,
            new DateTime(2026, 12, 2, 23, 59, 59, DateTimeKind.Utc),
            60);

        var task2 = TestDbContextFactory.CreateTestTask(
            _userId,
            "Task without estimate",
            TaskStatus.Todo,
            Priority.Medium,
            new DateTime(2026, 12, 1, 23, 30, 0, DateTimeKind.Utc),
            null);

        _context.Tasks.AddRange(task1, task2);
        await _context.SaveChangesAsync();

        var getPlanResult = await _getDayPlanHandler.Handle(
            new GetDayPlanQuery(new DateOnly(2026, 12, 2), "Europe/Kiev"),
            CancellationToken.None);

        getPlanResult.IsSuccess.Should().BeTrue();
        var basePlan = getPlanResult.Value;
        basePlan.Blocks.Should().Contain(b => b.SourceId == task2.Id);
        basePlan.Blocks.Should().NotContain(b => b.SourceId == task1.Id);

        var request = new PlanAssistantRequest(
            new DateOnly(2026, 12, 2),
            "Europe/Kiev",
            basePlan.PlanVersion,
            "analyze",
            null,
            "en");

        // Act
        var result = await _assistantHandler.Handle(
            new RunPlannerAssistantCommand(request),
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var response = result.Value;

        response.BasePlanVersion.Should().Be(basePlan.PlanVersion);
        response.Outcome.Should().Be("analysis");
        response.Summary.Should().NotBeNullOrEmpty();
        response.Insights.Should().NotBeEmpty();
        response.Changes.Should().BeEmpty();
        response.ProposedPlan.Should().BeNull();
    }

    [Fact]
    public async Task Suggest_WithoutChanges_ReturnsNoChange()
    {
        // Arrange
        var task = TestDbContextFactory.CreateTestTask(
            _userId,
            "Simple task",
            TaskStatus.Todo,
            Priority.Medium,
            null,
            30);

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        var getPlanResult = await _getDayPlanHandler.Handle(
            new GetDayPlanQuery(new DateOnly(2026, 12, 2), "Europe/Kiev"),
            CancellationToken.None);

        var basePlan = getPlanResult.Value;

        var request = new PlanAssistantRequest(
            new DateOnly(2026, 12, 2),
            "Europe/Kiev",
            basePlan.PlanVersion,
            "suggest",
            "Keep everything as is",
            "en");

        // Act
        var result = await _assistantHandler.Handle(
            new RunPlannerAssistantCommand(request),
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var response = result.Value;

        response.Outcome.Should().Be("no_change");
        response.Changes.Should().BeEmpty();
        response.ProposedPlan.Should().BeNull();
    }

    [Fact]
    public async Task Assistant_WithStaleVersion_ReturnsPlanStaleError()
    {
        // Arrange
        var task = TestDbContextFactory.CreateTestTask(
            _userId,
            "Task",
            TaskStatus.Todo,
            Priority.Medium,
            null,
            30);

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        var request = new PlanAssistantRequest(
            new DateOnly(2026, 12, 2),
            "Europe/Kiev",
            "outdated-plan-version-12345",
            "analyze",
            null,
            "en");

        // Act
        var result = await _assistantHandler.Handle(
            new RunPlannerAssistantCommand(request),
            CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("plan_stale");
    }

    [Fact]
    public async Task Assistant_WithInvalidMode_ReturnsInvalidRequest()
    {
        // Arrange
        var request = new PlanAssistantRequest(
            new DateOnly(2026, 12, 2),
            "Europe/Kiev",
            "version",
            "invalid_mode",
            null,
            "en");

        // Act
        var result = await _assistantHandler.Handle(
            new RunPlannerAssistantCommand(request),
            CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("invalid_request");
    }

    [Fact]
    public async Task Assistant_WithLongInstruction_ReturnsInvalidRequest()
    {
        // Arrange
        var longInstruction = new string('x', 1001);
        
        var request = new PlanAssistantRequest(
            new DateOnly(2026, 12, 2),
            "Europe/Kiev",
            "version",
            "suggest",
            longInstruction,
            "en");

        // Act
        var result = await _assistantHandler.Handle(
            new RunPlannerAssistantCommand(request),
            CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be("invalid_request");
    }

    [Fact]
    public async Task Assistant_PreviewMode_DoesNotModifyData()
    {
        // Arrange
        var task = TestDbContextFactory.CreateTestTask(
            _userId,
            "Task",
            TaskStatus.Todo,
            Priority.Medium,
            null,
            30);

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        var originalTitle = task.Title;
        var originalStatus = task.Status;
        var originalEstimate = task.EstimatedTimeMinutes;

        var getPlanResult = await _getDayPlanHandler.Handle(
            new GetDayPlanQuery(new DateOnly(2026, 12, 2), "Europe/Kiev"),
            CancellationToken.None);

        var request = new PlanAssistantRequest(
            new DateOnly(2026, 12, 2),
            "Europe/Kiev",
            getPlanResult.Value.PlanVersion,
            "suggest",
            "Move everything to the morning",
            "en");

        // Act
        await _assistantHandler.Handle(
            new RunPlannerAssistantCommand(request),
            CancellationToken.None);

        // Assert - data should remain unchanged
        _context.Entry(task).Reload();
        task.Title.Should().Be(originalTitle);
        task.Status.Should().Be(originalStatus);
        task.EstimatedTimeMinutes.Should().Be(originalEstimate);
    }

    [Fact]
    public async Task GetDayPlan_WithoutAiKey_StillWorks()
    {
        // Arrange - AI is not required for basic planning
        var task = TestDbContextFactory.CreateTestTask(
            _userId,
            "Task",
            TaskStatus.Todo,
            Priority.Medium,
            new DateTime(2026, 12, 2, 12, 0, 0, DateTimeKind.Utc),
            60);

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        // Act
        var result = await _getDayPlanHandler.Handle(
            new GetDayPlanQuery(new DateOnly(2026, 12, 2), "Europe/Kiev"),
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var plan = result.Value;

        plan.Blocks.Should().NotBeEmpty();
        plan.PlanVersion.Should().NotBeNullOrEmpty();
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    private class TestCurrentUserService : ICurrentUserService
    {
        public TestCurrentUserService(Guid userId)
        {
            UserId = userId;
            Email = "test@example.com";
        }

        public Guid UserId { get; }
        public string Email { get; }
    }

    private class TestTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _fixedTime;

        public TestTimeProvider(DateTimeOffset fixedTime)
        {
            _fixedTime = fixedTime;
        }

        public override DateTimeOffset GetUtcNow() => _fixedTime.ToUniversalTime();
    }

    private class TestRequestContext : IRequestContext
    {
        public string RequestId => "test-request-123";
    }

    private class TestLogger<T> : Microsoft.Extensions.Logging.ILogger<T>
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(Microsoft.Extensions.Logging.LogLevel logLevel) => false;
        public void Log<TState>(Microsoft.Extensions.Logging.LogLevel logLevel, Microsoft.Extensions.Logging.EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) { }
    }
}
