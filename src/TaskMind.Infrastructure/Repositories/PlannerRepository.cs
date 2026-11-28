using Microsoft.EntityFrameworkCore;
using TaskMind.Application.Features.Planner.Abstractions;
using TaskMind.Application.Features.Planner.Models;
using TaskStatus = TaskMind.Domain.Enums.TaskStatus;
using TaskMind.Infrastructure.Persistence;

namespace TaskMind.Infrastructure.Repositories;

/// <summary>
/// Read-only repository for the planner. It never writes.
/// </summary>
public sealed class PlannerRepository : IPlannerRepository
{
    private readonly ApplicationDbContext _context;

    public PlannerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PlannerUserRecord?> GetUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new PlannerUserRecord(
                u.Id,
                u.WorkingHoursStart,
                u.WorkingHoursEnd))
            .FirstOrDefaultAsync(cancellationToken);

        return user;
    }

    public async Task<IReadOnlyList<PlannerTaskRecord>> GetActiveTasksAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var tasks = await _context.Tasks
            .AsNoTracking()
            .Where(t => t.UserId == userId
                        && t.Status != TaskStatus.Done)
            .Select(t => new PlannerTaskRecord(
                t.Id,
                t.Title,
                t.Status,
                t.Priority,
                t.DueAt,
                t.EstimatedTimeMinutes,
                t.CategoryId, t.PlannedDate, t.PlannedStart))
            .ToListAsync(cancellationToken);

        return tasks;
    }

    public async Task<IReadOnlyList<PlannerEventRecord>> GetEventsAsync(
        Guid userId,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        var events = await _context.Events
            .AsNoTracking()
            .Where(e => e.UserId == userId && e.Date == date)
            .Select(e => new PlannerEventRecord(
                e.Id,
                e.Title,
                e.Date,
                e.IsAllDay,
                e.StartTime,
                e.EndTime,
                e.Color.Value))
            .ToListAsync(cancellationToken);

        return events;
    }

    public async Task<IReadOnlyList<PlannerCategoryRecord>> GetCategoriesAsync(
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken)
    {
        if (ids.Count == 0)
        {
            return Array.Empty<PlannerCategoryRecord>();
        }

        var categories = await _context.Categories
            .AsNoTracking()
            .Where(c => ids.Contains(c.Id))
            .Select(c => new PlannerCategoryRecord(
                c.Id,
                c.Name,
                c.Color.Value))
            .ToListAsync(cancellationToken);

        return categories;
    }
}
