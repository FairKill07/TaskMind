using TaskMind.Domain.Entities;

namespace TaskMind.Application.Common.Interfaces;

public interface IAppearanceSettingsRepository
{
    System.Threading.Tasks.Task<AppearanceSettings?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task AddAsync(AppearanceSettings settings, CancellationToken cancellationToken = default);
    void Update(AppearanceSettings settings);
}
