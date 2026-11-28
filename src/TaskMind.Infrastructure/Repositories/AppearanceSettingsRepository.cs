using Microsoft.EntityFrameworkCore;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Domain.Entities;
using TaskMind.Infrastructure.Persistence;

namespace TaskMind.Infrastructure.Repositories;

public class AppearanceSettingsRepository : IAppearanceSettingsRepository
{
    private readonly ApplicationDbContext _context;

    public AppearanceSettingsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async System.Threading.Tasks.Task<AppearanceSettings?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.AppearanceSettings
            .FirstOrDefaultAsync(a => a.UserId == userId, cancellationToken);
    }

    public async System.Threading.Tasks.Task AddAsync(AppearanceSettings settings, CancellationToken cancellationToken = default)
    {
        await _context.AppearanceSettings.AddAsync(settings, cancellationToken);
    }

    public void Update(AppearanceSettings settings)
    {
        _context.AppearanceSettings.Update(settings);
    }
}
