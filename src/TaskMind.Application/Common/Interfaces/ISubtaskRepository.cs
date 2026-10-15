using TaskMind.Domain.Entities;

namespace TaskMind.Application.Common.Interfaces;

public interface ISubtaskRepository
{
    System.Threading.Tasks.Task<Subtask?> GetByIdAsync(Guid id);
    System.Threading.Tasks.Task AddAsync(Subtask subtask);
    System.Threading.Tasks.Task UpdateAsync(Subtask subtask);
    System.Threading.Tasks.Task DeleteAsync(Subtask subtask);
}
