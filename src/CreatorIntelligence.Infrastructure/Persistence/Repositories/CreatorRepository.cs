using CreatorIntelligence.Application.Abstractions.Repositories;
using CreatorIntelligence.Domain.Entities;
using CreatorIntelligence.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CreatorIntelligence.Infrastructure.Persistence.Repositories;

public class CreatorRepository : ICreatorRepository
{
    private readonly CreatorIntelligenceDbContext _context;

    public CreatorRepository(CreatorIntelligenceDbContext context)
    {
        _context = context;
    }

    public async Task<Creator?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Creators
            .Include(c => c.Profile)
            .Include(c => c.Niches)
            .Include(c => c.ContentStyles)
            .Include(c => c.Preferences)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Creator?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await _context.Creators
            .Include(c => c.Profile)
            .Include(c => c.Niches)
            .Include(c => c.ContentStyles)
            .Include(c => c.Preferences)
            .FirstOrDefaultAsync(
                c => c.Email == email,
                cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await _context.Creators
            .AnyAsync(c => c.Email == email, cancellationToken);
    }

    public async Task AddAsync(
        Creator creator,
        CancellationToken cancellationToken = default)
    {
        await _context.Creators.AddAsync(creator, cancellationToken);
    }

    public Task UpdateAsync(
        Creator creator,
        CancellationToken cancellationToken = default)
    {
        _context.Creators.Update(creator);
        return Task.CompletedTask;
    }
public async Task<bool> ExistsByUsernameAsync(
    string username,
    CancellationToken cancellationToken = default)
{
    return await _context.Creators
        .AnyAsync(c => c.Username == username, cancellationToken);
}

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}