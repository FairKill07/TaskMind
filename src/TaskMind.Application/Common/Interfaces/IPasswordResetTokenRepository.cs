using TaskMind.Domain.Entities;

namespace TaskMind.Application.Common.Interfaces;

public interface IPasswordResetTokenRepository
{
    System.Threading.Tasks.Task<PasswordResetToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<List<PasswordResetToken>> GetAllValidTokensAsync(CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task AddAsync(PasswordResetToken token, CancellationToken cancellationToken = default);
    void Update(PasswordResetToken token);
    System.Threading.Tasks.Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default);
}
