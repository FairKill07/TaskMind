using TaskMind.Domain.Entities;
using TaskMind.Domain.Enums;

namespace TaskMind.Application.Common.Interfaces;

public interface ITaskRepository
{
    System.Threading.Tasks.Task<Domain.Entities.Task?> GetByIdAsync(Guid id);
    System.Threading.Tasks.Task<Domain.Entities.Task?> GetByIdWithDetailsAsync(Guid id);
    System.Threading.Tasks.Task<List<Domain.Entities.Task>> GetUserTasksWithDetailsAsync(
        Guid userId,
        Domain.Enums.TaskStatus? status = null,
        Priority? priority = null,
        Guid? categoryId = null,
        string? tag = null,
        string? search = null);
    System.Threading.Tasks.Task AddAsync(Domain.Entities.Task task);
    System.Threading.Tasks.Task UpdateAsync(Domain.Entities.Task task);
    System.Threading.Tasks.Task DeleteAsync(Domain.Entities.Task task);
    System.Threading.Tasks.Task<List<Domain.Entities.Task>> GetTasksInRangeAsync(
        Guid userId, 
        DateTime startDate, 
        DateTime endDate, 
        CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<List<Domain.Entities.Task>> GetTasksCreatedInRangeAsync(
        Guid userId,
        DateTime startUtc,
        DateTime endUtc,
        CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<List<Domain.Entities.Task>> GetTasksCompletedInRangeAsync(
        Guid userId,
        DateTime startUtc,
        DateTime endUtc,
        CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<int> CountOverdueTasksAsync(
        Guid userId,
        DateTime nowUtc,
        CancellationToken cancellationToken = default);
}
