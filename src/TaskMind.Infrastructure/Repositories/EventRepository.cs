using Microsoft.EntityFrameworkCore;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Domain.Entities;
using TaskMind.Infrastructure.Persistence;

namespace TaskMind.Infrastructure.Repositories;

public class EventRepository : IEventRepository
{
    private readonly ApplicationDbContext _context;

    public EventRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async System.Threading.Tasks.Task<Event?> GetByIdAsync(Guid id)
    {
        return await _context.Events
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async System.Threading.Tasks.Task<List<Event>> GetByDateRangeAsync(Guid userId, DateOnly startDate, DateOnly endDate)
    {
        return await _context.Events
            .Where(e => e.UserId == userId && e.Date >= startDate && e.Date <= endDate)
            .OrderBy(e => e.Date)
            .ThenBy(e => e.StartTime)
            .ToListAsync();
    }

    public async System.Threading.Tasks.Task AddAsync(Event @event)
    {
        await _context.Events.AddAsync(@event);
    }

    public System.Threading.Tasks.Task UpdateAsync(Event @event)
    {
        _context.Events.Update(@event);
        return System.Threading.Tasks.Task.CompletedTask;
    }

    public System.Threading.Tasks.Task DeleteAsync(Event @event)
    {
        _context.Events.Remove(@event);
        return System.Threading.Tasks.Task.CompletedTask;
    }

    public async System.Threading.Tasks.Task<List<Event>> GetEventsByDateAsync(Guid userId, DateTime date, CancellationToken cancellationToken = default)
    {
        var dateOnly = DateOnly.FromDateTime(date);
        return await _context.Events
            .Where(e => e.UserId == userId && e.Date == dateOnly)
            .OrderBy(e => e.StartTime)
            .ToListAsync(cancellationToken);
    }
}
