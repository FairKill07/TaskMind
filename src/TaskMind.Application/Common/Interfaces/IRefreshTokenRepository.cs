using TaskMind.Domain.Entities;

namespace TaskMind.Application.Common.Interfaces;

public interface IRefreshTokenRepository
{
    System.Threading.Tasks.Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<IEnumerable<RefreshToken>> GetAllByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<List<RefreshToken>> GetAllValidTokensAsync(CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);
    void Update(RefreshToken refreshToken);
    void Delete(RefreshToken refreshToken);
    System.Threading.Tasks.Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default);
}
