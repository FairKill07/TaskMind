using TaskMind.Domain.Entities;

namespace TaskMind.Application.Common.Interfaces;

public interface ITagRepository
{
    System.Threading.Tasks.Task<Tag?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<Tag?> GetByNameAsync(string name, Guid userId, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<IEnumerable<Tag>> GetAllByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<IEnumerable<Tag>> SearchByNameAsync(string searchTerm, Guid userId, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task AddAsync(Tag tag, CancellationToken cancellationToken = default);
    void Delete(Tag tag);
}
