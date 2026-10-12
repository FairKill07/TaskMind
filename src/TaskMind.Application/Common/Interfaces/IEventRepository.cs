using TaskMind.Domain.Entities;

namespace TaskMind.Application.Common.Interfaces;

public interface IEventRepository
{
    System.Threading.Tasks.Task<Event?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<IEnumerable<Event>> GetByDateRangeAsync(Guid userId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task AddAsync(Event @event, CancellationToken cancellationToken = default);
    void Update(Event @event);
    void Delete(Event @event);
}
