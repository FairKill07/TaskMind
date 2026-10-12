using Microsoft.EntityFrameworkCore;
using TaskMind.Application.Common.Interfaces;
using TaskMind.Domain.Entities;
using TaskMind.Infrastructure.Persistence;

namespace TaskMind.Infrastructure.Repositories;

public class TagRepository : ITagRepository
{
    private readonly ApplicationDbContext _context;

    public TagRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async System.Threading.Tasks.Task<Tag?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Tags
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId, cancellationToken);
    }

    public async System.Threading.Tasks.Task<Tag?> GetByNameAsync(string name, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Tags
            .FirstOrDefaultAsync(t => t.Name.ToLower() == name.ToLower() && t.UserId == userId, cancellationToken);
    }

    public async System.Threading.Tasks.Task<IEnumerable<Tag>> GetAllByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Tags
            .Where(t => t.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async System.Threading.Tasks.Task<IEnumerable<Tag>> SearchByNameAsync(string searchTerm, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Tags
            .Where(t => t.UserId == userId && t.Name.ToLower().Contains(searchTerm.ToLower()))
            .ToListAsync(cancellationToken);
    }

    public async System.Threading.Tasks.Task AddAsync(Tag tag, CancellationToken cancellationToken = default)
    {
        await _context.Tags.AddAsync(tag, cancellationToken);
    }

    public void Delete(Tag tag)
    {
        _context.Tags.Remove(tag);
    }
}
