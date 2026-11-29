using Microsoft.EntityFrameworkCore;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Domain.Enums;
using TaskMind.Infrastructure.Persistence;

namespace TaskMind.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly ApplicationDbContext _context;

    public TaskRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async System.Threading.Tasks.Task<Domain.Entities.Task?> GetByIdAsync(Guid id)
    {
        return await _context.Tasks
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async System.Threading.Tasks.Task<Domain.Entities.Task?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _context.Tasks
            .Include(t => t.Subtasks)
            .Include(t => t.Tags)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async System.Threading.Tasks.Task<List<Domain.Entities.Task>> GetUserTasksWithDetailsAsync(
        Guid userId,
        Domain.Enums.TaskStatus? status = null,
        Priority? priority = null,
        Guid? categoryId = null,
        string? tag = null,
        string? search = null)
    {
        var query = _context.Tasks
            .Include(t => t.Subtasks)
            .Include(t => t.Tags)
            .Where(t => t.UserId == userId);

        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        if (priority.HasValue)
        {
            query = query.Where(t => t.Priority == priority.Value);
        }

        if (categoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(tag))
        {
            query = query.Where(t => t.Tags.Any(tg => tg.Name.ToLower() == tag.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(t => 
                t.Title.ToLower().Contains(searchLower) || 
                (t.Description != null && t.Description.ToLower().Contains(searchLower)));
        }

        return await query.ToListAsync();
    }

    public async System.Threading.Tasks.Task AddAsync(Domain.Entities.Task task)
    {
        await _context.Tasks.AddAsync(task);
    }

    public System.Threading.Tasks.Task UpdateAsync(Domain.Entities.Task task)
    {
        _context.Tasks.Update(task);
        return System.Threading.Tasks.Task.CompletedTask;
    }

    public System.Threading.Tasks.Task DeleteAsync(Domain.Entities.Task task)
    {
        _context.Tasks.Remove(task);
        return System.Threading.Tasks.Task.CompletedTask;
    }

    public async System.Threading.Tasks.Task<List<Domain.Entities.Task>> GetTasksInRangeAsync(
        Guid userId, 
        DateTime startDate, 
        DateTime endDate, 
        CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Include(t => t.Subtasks)
            .Include(t => t.Tags)
            .Where(t => t.UserId == userId && t.CreatedAt >= startDate && t.CreatedAt <= endDate)
            .ToListAsync(cancellationToken);
    }

    public async System.Threading.Tasks.Task<List<Domain.Entities.Task>> GetTasksCreatedInRangeAsync(
        Guid userId,
        DateTime startUtc,
        DateTime endUtc,
        CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .AsNoTracking()
            .Where(t => t.UserId == userId && t.CreatedAt >= startUtc && t.CreatedAt < endUtc)
            .ToListAsync(cancellationToken);
    }

    public async System.Threading.Tasks.Task<List<Domain.Entities.Task>> GetTasksCompletedInRangeAsync(
        Guid userId,
        DateTime startUtc,
        DateTime endUtc,
        CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .AsNoTracking()
            .Where(t => t.UserId == userId
                        && t.CompletedAt != null
                        && t.CompletedAt >= startUtc
                        && t.CompletedAt < endUtc)
            .ToListAsync(cancellationToken);
    }

    public async System.Threading.Tasks.Task<int> CountOverdueTasksAsync(
        Guid userId,
        DateTime nowUtc,
        CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .AsNoTracking()
            .CountAsync(t => t.UserId == userId
                             && t.Status != Domain.Enums.TaskStatus.Done
                             && t.DueAt != null
                             && t.DueAt < nowUtc,
                cancellationToken);
    }
}
