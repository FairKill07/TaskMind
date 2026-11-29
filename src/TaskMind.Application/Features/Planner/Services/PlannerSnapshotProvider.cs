using TaskMind.Application.Common;
using TaskMind.Application.Features.Planner.Abstractions;
using TaskMind.Application.Features.Planner.Models;

namespace TaskMind.Application.Features.Planner.Services;

/// <summary>
/// Loads only the data required by the planner and converts it to local-minute form.
/// It never writes to the database.
/// </summary>
public sealed class PlannerSnapshotProvider : IPlannerSnapshotProvider
{
    private readonly IPlannerRepository _repository;
    private readonly PlannerRules _rules;

    public PlannerSnapshotProvider(IPlannerRepository repository, PlannerRules rules)
    {
        _repository = repository;
        _rules = rules;
    }

    public async Task<Result<PlannerSnapshot>> BuildAsync(
        Guid userId,
        DateOnly date,
        string? timeZoneId,
        CancellationToken cancellationToken)
    {
        if (userId == Guid.Empty)
        {
            return Result.Failure<PlannerSnapshot>(Error.PlannerUnauthorized());
        }

        if (!TimeZoneResolver.TryResolve(timeZoneId, out var timeZone, out var timeZoneError))
        {
            return Result.Failure<PlannerSnapshot>(Error.InvalidRequest(timeZoneError));
        }

        var user = await _repository.GetUserAsync(userId, cancellationToken);
        if (user is null)
        {
            return Result.Failure<PlannerSnapshot>(Error.PlannerUnauthorized());
        }

        var activeTasks = await _repository.GetActiveTasksAsync(userId, cancellationToken);
        var taskRecords = activeTasks.Where(t => t.PlannedDate is {} planned ? planned == date : NormalizeUtc(t.DueAt) is DateTime due &&
            DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(due, timeZone)) == date).ToList();
        var eventRecords = await _repository.GetEventsAsync(userId, date, cancellationToken);

        var categoryIds = taskRecords
            .Where(t => t.CategoryId.HasValue)
            .Select(t => t.CategoryId!.Value)
            .Distinct()
            .ToList();

        var categoryRecords = categoryIds.Count == 0
            ? Array.Empty<PlannerCategoryRecord>()
            : await _repository.GetCategoriesAsync(categoryIds, cancellationToken);

        var tasks = taskRecords
            .Select(t => new PlannerTask(
                t.Id,
                t.Title,
                t.Status,
                t.Priority,
                NormalizeUtc(t.DueAt),
                t.EstimatedTimeMinutes,
                t.CategoryId, ToMinute(t.PlannedStart)))
            .ToList();

        var events = eventRecords
            .Select(e => new PlannerEvent(
                e.Id,
                e.Title,
                e.Date,
                e.IsAllDay,
                ToMinute(e.IsAllDay ? null : e.StartTime),
                ToMinute(e.IsAllDay ? null : e.EndTime),
                e.Color))
            .ToList();

        var categories = categoryRecords.ToDictionary(
            c => c.Id,
            c => new PlannerCategory(c.Id, c.Name, c.Color));

        var snapshot = new PlannerSnapshot(
            userId,
            date,
            timeZoneId!.Trim(),
            timeZone,
            ToMinute(user.WorkingHoursStart) ?? 0,
            ToMinute(user.WorkingHoursEnd) ?? 0,
            tasks,
            events,
            categories,
            _rules);

        return Result.Success(snapshot);
    }

    private static int? ToMinute(TimeOnly? value)
    {
        return value.HasValue ? value.Value.Hour * 60 + value.Value.Minute : null;
    }

    private static DateTime? NormalizeUtc(DateTime? value)
    {
        if (!value.HasValue)
        {
            return null;
        }

        return value.Value.Kind switch
        {
            DateTimeKind.Utc => value.Value,
            DateTimeKind.Local => value.Value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value.Value, DateTimeKind.Utc)
        };
    }
}
