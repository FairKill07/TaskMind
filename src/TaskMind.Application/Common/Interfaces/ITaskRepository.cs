using TaskMind.Domain.Entities;

namespace TaskMind.Application.Common.Interfaces;

public interface ITaskRepository
{
    System.Threading.Tasks.Task<Domain.Entities.Task?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<IEnumerable<Domain.Entities.Task>> GetAllByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task AddAsync(Domain.Entities.Task task, CancellationToken cancellationToken = default);
    void Update(Domain.Entities.Task task);
    void Delete(Domain.Entities.Task task);
}
