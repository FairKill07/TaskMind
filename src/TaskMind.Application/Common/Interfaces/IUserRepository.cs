using TaskMind.Domain.Entities;

namespace TaskMind.Application.Common.Interfaces;

public interface IUserRepository
{
    System.Threading.Tasks.Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task AddAsync(User user, CancellationToken cancellationToken = default);
    void Update(User user);
    void Delete(User user);
}
