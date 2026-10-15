using TaskMind.Domain.Entities;

namespace TaskMind.Application.Common.Interfaces;

public interface IEventRepository
{
    System.Threading.Tasks.Task<Event?> GetByIdAsync(Guid id);
    System.Threading.Tasks.Task<List<Event>> GetByDateRangeAsync(Guid userId, DateOnly startDate, DateOnly endDate);
    System.Threading.Tasks.Task<List<Event>> GetEventsByDateAsync(Guid userId, DateTime date, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task AddAsync(Event @event);
    System.Threading.Tasks.Task UpdateAsync(Event @event);
    System.Threading.Tasks.Task DeleteAsync(Event @event);
}
