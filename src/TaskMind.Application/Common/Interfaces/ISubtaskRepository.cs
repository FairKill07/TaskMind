using TaskMind.Domain.Entities;

namespace TaskMind.Application.Common.Interfaces;

public interface ISubtaskRepository
{
    System.Threading.Tasks.Task<Subtask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task AddAsync(Subtask subtask, CancellationToken cancellationToken = default);
    void Update(Subtask subtask);
    void Delete(Subtask subtask);
}
