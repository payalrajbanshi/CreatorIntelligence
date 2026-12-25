
using CreatorIntelligence.Application.Abstractions.Repositories;
using CreatorIntelligence.Application.Abstractions.Services;
using CreatorIntelligence.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace CreatorIntelligence.Application.Services.Creators;

public class CreatorContentStyleService : ICreatorContentStyleService
{
    private readonly ICreatorRepository _creatorRepository;

    public CreatorContentStyleService(ICreatorRepository creatorRepository)
    {
        _creatorRepository = creatorRepository;
    }

    public async Task<IReadOnlyList<string>?> GetContentStylesAsync(
        Guid creatorId,
        CancellationToken cancellationToken = default)
    {
        var creator = await _creatorRepository.GetByIdAsync(
            creatorId, cancellationToken);

        if (creator is null)
            return null;

        return creator.ContentStyles
            .Select(style => style.StyleName)
            .ToList();
    }

    public async Task<IReadOnlyList<string>?> UpdateContentStylesAsync(
        Guid creatorId,
        IReadOnlyList<string> contentStyles,
        CancellationToken cancellationToken = default)
    {
        if (contentStyles is null || contentStyles.Count == 0)
            throw new ValidationException(
                "At least one content style is required.");

        var normalizedStyles = contentStyles
            .Where(style => !string.IsNullOrWhiteSpace(style))
            .Select(style => style.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (normalizedStyles.Count == 0)
            throw new ValidationException(
                "At least one valid content style is required.");

        if (normalizedStyles.Any(style => style.Length > 100))
            throw new ValidationException(
                "Content styles cannot exceed 100 characters.");

        var creator = await _creatorRepository.GetByIdAsync(
            creatorId, cancellationToken);

        if (creator is null)
            return null;

        var existingStyles = creator.ContentStyles.ToList();

        creator.ContentStyles.Clear();

        foreach (var existingStyle in existingStyles)
        {
            creator.ContentStyles.Remove(existingStyle);
        }

        foreach (var style in normalizedStyles)
        {
            creator.ContentStyles.Add(new CreatorContentStyle
            {
                Id = Guid.NewGuid(),
                CreatorId = creatorId,
                StyleName = style
            });
        }

        creator.UpdatedAt = DateTime.UtcNow;

        await _creatorRepository.SaveChangesAsync(cancellationToken);

        return normalizedStyles;
    }
}
