using Microsoft.EntityFrameworkCore;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Domain.Entities;
using TaskMind.Infrastructure.Persistence;

namespace TaskMind.Infrastructure.Repositories;

public class EmailVerificationTokenRepository : IEmailVerificationTokenRepository
{
    private readonly ApplicationDbContext _context;

    public EmailVerificationTokenRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async System.Threading.Tasks.Task<EmailVerificationToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        return await _context.EmailVerificationTokens
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);
    }

    public async System.Threading.Tasks.Task<List<EmailVerificationToken>> GetAllValidTokensAsync(CancellationToken cancellationToken = default)
    {
        return await _context.EmailVerificationTokens
            .Where(t => t.ExpiresAt > DateTime.UtcNow && t.UsedAt == null)
            .ToListAsync(cancellationToken);
    }

    public async System.Threading.Tasks.Task AddAsync(EmailVerificationToken token, CancellationToken cancellationToken = default)
    {
        await _context.EmailVerificationTokens.AddAsync(token, cancellationToken);
    }

    public void Update(EmailVerificationToken token)
    {
        _context.EmailVerificationTokens.Update(token);
    }

    public async System.Threading.Tasks.Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default)
    {
        var expiredTokens = await _context.EmailVerificationTokens
            .Where(t => t.ExpiresAt < DateTime.UtcNow || t.UsedAt != null)
            .ToListAsync(cancellationToken);

        _context.EmailVerificationTokens.RemoveRange(expiredTokens);
    }
}
