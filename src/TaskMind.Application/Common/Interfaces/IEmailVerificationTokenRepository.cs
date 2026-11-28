using TaskMind.Domain.Entities;

namespace TaskMind.Application.Common.Interfaces;

public interface IEmailVerificationTokenRepository
{
    System.Threading.Tasks.Task<EmailVerificationToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<List<EmailVerificationToken>> GetAllValidTokensAsync(CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task AddAsync(EmailVerificationToken token, CancellationToken cancellationToken = default);
    void Update(EmailVerificationToken token);
    System.Threading.Tasks.Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default);
}
