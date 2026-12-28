namespace CreatorIntelligence.Application.Abstractions.Services;

public interface ICampaignAnalysisService
{
    Task AnalyzeAndSaveAsync(
        CancellationToken cancellationToken = default);
}