using CreatorIntelligence.Domain.Entities;

namespace CreatorIntelligence.Application.Abstractions.Repositories;

public interface ICreatorRepository
{
    Task<Creator?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Creator?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
Task<bool> ExistsByUsernameAsync(
    string username,
    CancellationToken cancellationToken = default);

    Task AddAsync(Creator creator, CancellationToken cancellationToken = default);

    Task UpdateAsync(Creator creator, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}