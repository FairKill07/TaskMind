using Microsoft.EntityFrameworkCore;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Domain.Entities;
using TaskMind.Infrastructure.Persistence;

namespace TaskMind.Infrastructure.Repositories;

public class PasswordResetTokenRepository : IPasswordResetTokenRepository
{
    private readonly ApplicationDbContext _context;

    public PasswordResetTokenRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async System.Threading.Tasks.Task<PasswordResetToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        return await _context.PasswordResetTokens
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);
    }

    public async System.Threading.Tasks.Task<List<PasswordResetToken>> GetAllValidTokensAsync(CancellationToken cancellationToken = default)
    {
        return await _context.PasswordResetTokens
            .Where(t => t.ExpiresAt > DateTime.UtcNow && t.UsedAt == null)
            .ToListAsync(cancellationToken);
    }

    public async System.Threading.Tasks.Task AddAsync(PasswordResetToken token, CancellationToken cancellationToken = default)
    {
        await _context.PasswordResetTokens.AddAsync(token, cancellationToken);
    }

    public void Update(PasswordResetToken token)
    {
        _context.PasswordResetTokens.Update(token);
    }

    public async System.Threading.Tasks.Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default)
    {
        var expiredTokens = await _context.PasswordResetTokens
            .Where(t => t.ExpiresAt < DateTime.UtcNow || t.UsedAt != null)
            .ToListAsync(cancellationToken);

        _context.PasswordResetTokens.RemoveRange(expiredTokens);
    }
}
