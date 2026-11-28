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

    public async System.Threading.Tasks.Task<Subtask?> GetByIdAsync(Guid id)
    {
        return await _context.Subtasks
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async System.Threading.Tasks.Task AddAsync(Subtask subtask)
    {
        await _context.Subtasks.AddAsync(subtask);
    }

    public System.Threading.Tasks.Task UpdateAsync(Subtask subtask)
    {
        _context.Subtasks.Update(subtask);
        return System.Threading.Tasks.Task.CompletedTask;
    }

    public System.Threading.Tasks.Task DeleteAsync(Subtask subtask)
    {
        _context.Subtasks.Remove(subtask);
        return System.Threading.Tasks.Task.CompletedTask;
    }
}
