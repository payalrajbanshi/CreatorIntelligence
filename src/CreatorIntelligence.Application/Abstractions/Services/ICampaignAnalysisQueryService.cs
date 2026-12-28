namespace CreatorIntelligence.Application.Abstractions.Services;

public interface ICampaignAnalysisQueryService
{
    Task<object?> GetLatestAnalysisAsync(
        CancellationToken cancellationToken = default);
}