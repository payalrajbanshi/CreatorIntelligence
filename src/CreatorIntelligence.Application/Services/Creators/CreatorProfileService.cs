using System.ComponentModel.DataAnnotations;
using CreatorIntelligence.Application.Abstractions.Repositories;
using CreatorIntelligence.Application.Abstractions.Services;
using CreatorIntelligence.Application.DTOs.Creators.Requests;
using CreatorIntelligence.Application.DTOs.Creators.Responses;


namespace CreatorIntelligence.Application.Services.Creators;

public class CreatorProfileService : ICreatorProfileService
{
    private readonly ICreatorRepository _creatorRepository;

    public CreatorProfileService(ICreatorRepository creatorRepository)
    {
        _creatorRepository = creatorRepository;
    }

    public async Task<CreatorDetailsResponse?> UpdateAsync(
        Guid creatorId,
        UpdateCreatorProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        var creator = await _creatorRepository.GetByIdAsync(
            creatorId, cancellationToken);

        if (creator is null)
            return null;

        if (string.IsNullOrWhiteSpace(request.FullName))
            throw new ValidationException("Full name is required.");

        if (string.IsNullOrWhiteSpace(request.Username))
            throw new ValidationException("Username is required.");

        var experienceLevel = request.ExperienceLevel?.Trim();

        if (experienceLevel is not ("Beginner" or "Intermediate" or "Experienced"))
            throw new ValidationException("Invalid experience level.");

        creator.FullName = request.FullName.Trim();
        creator.Username = request.Username.Trim();
        creator.UpdatedAt = DateTime.UtcNow;

        if (creator.Profile is null)
        {
            creator.Profile = new CreatorIntelligence.Domain.Entities.CreatorProfile
            {
                Id = Guid.NewGuid(),
                CreatorId = creator.Id,
                CreatedAt = DateTime.UtcNow
            };
        }

        creator.Profile.Bio = request.Bio?.Trim();
        creator.Profile.ExperienceLevel = experienceLevel;
        creator.Profile.PreferredFormat = request.PreferredFormat?.Trim();
        creator.Profile.UpdatedAt = DateTime.UtcNow;

        await _creatorRepository.UpdateAsync(creator, cancellationToken);
        await _creatorRepository.SaveChangesAsync(cancellationToken);

        return new CreatorDetailsResponse
        {
            Id = creator.Id,
            FullName = creator.FullName,
            Email = creator.Email,
            Username = creator.Username,
            Profile = new CreatorProfileResponse
            {
                Bio = creator.Profile.Bio,
                ExperienceLevel = creator.Profile.ExperienceLevel,
                PreferredFormat = creator.Profile.PreferredFormat
            },
            Niches = creator.Niches.Select(n => n.NicheName).ToList(),
            ContentStyles = creator.ContentStyles.Select(s => s.StyleName).ToList(),
            Preferences = creator.Preferences.Select(p => new CreatorPreferenceResponse
            {
                PreferenceType = p.PreferenceType,
                PreferenceValue = p.PreferenceValue
            }).ToList(),
            CreatedAt = creator.CreatedAt
        };
    }
}