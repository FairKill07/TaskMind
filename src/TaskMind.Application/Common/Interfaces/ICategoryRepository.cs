using TaskMind.Domain.Entities;

namespace TaskMind.Application.Common.Interfaces;

public interface ICategoryRepository
{
    System.Threading.Tasks.Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<IEnumerable<Category>> GetAllAsync(CancellationToken cancellationToken = default);
}
