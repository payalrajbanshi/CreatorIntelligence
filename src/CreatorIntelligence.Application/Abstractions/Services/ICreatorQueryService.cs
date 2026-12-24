using CreatorIntelligence.Application.DTOs.Creators.Responses;

namespace CreatorIntelligence.Application.Abstractions.Services;

public interface ICreatorQueryService
{
    Task<CreatorDetailsResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}