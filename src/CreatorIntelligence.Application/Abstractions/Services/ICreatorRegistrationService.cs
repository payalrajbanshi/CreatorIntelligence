using CreatorIntelligence.Application.DTOs.Creators.Requests;
using CreatorIntelligence.Application.DTOs.Creators.Responses;

namespace CreatorIntelligence.Application.Abstractions.Services;

public interface ICreatorRegistrationService
{
    Task<CreatorRegistrationResponse> RegisterAsync(
        RegisterCreatorRequest request,
        CancellationToken cancellationToken = default);
}