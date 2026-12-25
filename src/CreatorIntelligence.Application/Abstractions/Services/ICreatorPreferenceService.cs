using CreatorIntelligence.Application.DTOs.Creators.Requests;
using CreatorIntelligence.Application.DTOs.Creators.Responses;

namespace CreatorIntelligence.Application.Abstractions.Services;

public interface ICreatorPreferenceService
{
    Task<IReadOnlyList<CreatorPreferenceResponse>?> GetPreferencesAsync(
        Guid creatorId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CreatorPreferenceResponse>?> UpdatePreferencesAsync(
        Guid creatorId,
        IReadOnlyList<CreatorPreferenceRequest> preferences,
        CancellationToken cancellationToken = default);
}