using CreatorIntelligence.Application.DTOs.Creators.Requests;
using CreatorIntelligence.Application.DTOs.Creators.Responses;

namespace CreatorIntelligence.Application.Abstractions.Services;

public interface ICreatorProfileService
{
    Task<CreatorDetailsResponse?> UpdateAsync(
        Guid creatorId,
        UpdateCreatorProfileRequest request,
        CancellationToken cancellationToken = default);
}