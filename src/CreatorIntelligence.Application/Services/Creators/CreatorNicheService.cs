using System.ComponentModel.DataAnnotations;
using CreatorIntelligence.Application.Abstractions.Repositories;
using CreatorIntelligence.Application.Abstractions.Services;
using CreatorIntelligence.Domain.Entities;

namespace CreatorIntelligence.Application.Services.Creators;

public class CreatorNicheService : ICreatorNicheService
{
    private readonly ICreatorRepository _creatorRepository;

    public CreatorNicheService(ICreatorRepository creatorRepository)
    {
        _creatorRepository = creatorRepository;
    }

    public async Task<List<string>?> GetNichesAsync(
        Guid creatorId,
        CancellationToken cancellationToken = default)
    {
        var creator = await _creatorRepository.GetByIdAsync(
            creatorId, cancellationToken);

        if (creator is null)
            return null;

        return creator.Niches
            .Select(n => n.NicheName)
            .ToList();
    }

    public async Task<List<string>?> UpdateNichesAsync(
        Guid creatorId,
        List<string> niches,
        CancellationToken cancellationToken = default)
    {
        var creator = await _creatorRepository.GetByIdAsync(
            creatorId, cancellationToken);

        if (creator is null)
            return null;

        if (niches is null || niches.Count == 0)
            throw new ValidationException(
                "At least one niche is required.");

        var normalizedNiches = niches
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Select(n => n.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (normalizedNiches.Count != niches.Count)
            throw new ValidationException(
                "Niche names cannot be empty or duplicated.");

        if (normalizedNiches.Any(n => n.Length > 100))
            throw new ValidationException(
                "Niche names cannot exceed 100 characters.");

        creator.Niches.Clear();

        foreach (var nicheName in normalizedNiches)
        {
            creator.Niches.Add(new CreatorNiche
            {
                Id = Guid.NewGuid(),
                CreatorId = creator.Id,
                NicheName = nicheName
            });
        }

        creator.UpdatedAt = DateTime.UtcNow;

        await _creatorRepository.UpdateAsync(
            creator, cancellationToken);

        await _creatorRepository.SaveChangesAsync(
            cancellationToken);

        return normalizedNiches;
    }
}