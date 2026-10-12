using Microsoft.EntityFrameworkCore;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Domain.Entities;
using TaskMind.Infrastructure.Persistence;

namespace TaskMind.Infrastructure.Repositories;

public class SubtaskRepository : ISubtaskRepository
{
    private readonly ApplicationDbContext _context;

    public SubtaskRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async System.Threading.Tasks.Task<Subtask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Subtasks
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public async System.Threading.Tasks.Task AddAsync(Subtask subtask, CancellationToken cancellationToken = default)
    {
        await _context.Subtasks.AddAsync(subtask, cancellationToken);
    }

    public void Update(Subtask subtask)
    {
        _context.Subtasks.Update(subtask);
    }

    public void Delete(Subtask subtask)
    {
        _context.Subtasks.Remove(subtask);
    }
}
