using CreatorIntelligence.Application.Abstractions.Repositories;
using CreatorIntelligence.Application.Abstractions.Services;
using CreatorIntelligence.Application.DTOs.Creators.Responses;

namespace CreatorIntelligence.Application.Services.Creators;

public class CreatorQueryService : ICreatorQueryService
{
    private readonly ICreatorRepository _creatorRepository;

    public CreatorQueryService(ICreatorRepository creatorRepository)
    {
        _creatorRepository = creatorRepository;
    }

    public async Task<CreatorDetailsResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var creator = await _creatorRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (creator is null)
            return null;

        return new CreatorDetailsResponse
        {
            Id = creator.Id,
            FullName = creator.FullName,
            Email = creator.Email,
            Username = creator.Username,

            Profile = creator.Profile is null
                ? null
                : new CreatorProfileResponse
                {
                    Bio = creator.Profile.Bio,
                    ExperienceLevel = creator.Profile.ExperienceLevel,
                    PreferredFormat = creator.Profile.PreferredFormat
                },

            Niches = creator.Niches
                .Select(n => n.NicheName)
                .ToList(),

            ContentStyles = creator.ContentStyles
                .Select(s => s.StyleName)
                .ToList(),

            Preferences = creator.Preferences
                .Select(p => new CreatorPreferenceResponse
                {
                    PreferenceType = p.PreferenceType,
                    PreferenceValue = p.PreferenceValue
                })
                .ToList(),

            CreatedAt = creator.CreatedAt
        };
    }
}