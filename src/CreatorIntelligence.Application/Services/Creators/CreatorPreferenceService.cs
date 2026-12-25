using CreatorIntelligence.Application.Abstractions.Repositories;
using CreatorIntelligence.Application.Abstractions.Services;
using CreatorIntelligence.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using CreatorIntelligence.Application.DTOs.Creators.Requests;
using CreatorIntelligence.Application.DTOs.Creators.Responses;

namespace CreatorIntelligence.Application.Services.Creators;

public class CreatorPreferenceService : ICreatorPreferenceService
{
    private readonly ICreatorRepository _creatorRepository;

    public CreatorPreferenceService(ICreatorRepository creatorRepository)
    {
        _creatorRepository = creatorRepository;
    }

    public async Task<IReadOnlyList<CreatorPreferenceResponse>?> GetPreferencesAsync(
        Guid creatorId,
        CancellationToken cancellationToken = default)
    {
        var creator = await _creatorRepository.GetByIdAsync(
            creatorId, cancellationToken);

        if (creator is null)
            return null;

        return creator.Preferences
            .Select(p => new CreatorPreferenceResponse
            {
                PreferenceType = p.PreferenceType,
                PreferenceValue = p.PreferenceValue
            })
            .ToList();
    }

    public async Task<IReadOnlyList<CreatorPreferenceResponse>?> UpdatePreferencesAsync(
        Guid creatorId,
        IReadOnlyList<CreatorPreferenceRequest> preferences,
        CancellationToken cancellationToken = default)
    {
        if (preferences is null || preferences.Count == 0)
            throw new ValidationException(
                "At least one preference is required.");

        var normalizedPreferences = preferences
            .Where(p =>
                !string.IsNullOrWhiteSpace(p.PreferenceType) &&
                !string.IsNullOrWhiteSpace(p.PreferenceValue))
            .Select(p => new CreatorPreferenceRequest
            {
                PreferenceType = p.PreferenceType.Trim(),
                PreferenceValue = p.PreferenceValue.Trim()
            })
            .ToList();

        if (normalizedPreferences.Count == 0)
            throw new ValidationException(
                "At least one valid preference is required.");

        if (normalizedPreferences.Any(p =>
            p.PreferenceType.Length > 100 ||
            p.PreferenceValue.Length > 500))
        {
            throw new ValidationException(
                "Preference type cannot exceed 100 characters and preference value cannot exceed 500 characters.");
        }

        var duplicateExists = normalizedPreferences
            .GroupBy(
                p => $"{p.PreferenceType}|{p.PreferenceValue}",
                StringComparer.OrdinalIgnoreCase)
            .Any(g => g.Count() > 1);

        if (duplicateExists)
            throw new ValidationException(
                "Duplicate preferences are not allowed.");

        var creator = await _creatorRepository.GetByIdAsync(
            creatorId, cancellationToken);

        if (creator is null)
            return null;

        // Replace the existing preferences.
        foreach (var existingPreference in creator.Preferences.ToList())
        {
            creator.Preferences.Remove(existingPreference);
        }

        foreach (var preference in normalizedPreferences)
        {
            creator.Preferences.Add(new CreatorPreference
            {
                Id = Guid.NewGuid(),
                CreatorId = creatorId,
                PreferenceType = preference.PreferenceType,
                PreferenceValue = preference.PreferenceValue
            });
        }

        creator.UpdatedAt = DateTime.UtcNow;

        await _creatorRepository.SaveChangesAsync(cancellationToken);

        return normalizedPreferences
            .Select(p => new CreatorPreferenceResponse
            {
                PreferenceType = p.PreferenceType,
                PreferenceValue = p.PreferenceValue
            })
            .ToList();
    }
}
