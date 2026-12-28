using CreatorIntelligence.Application.Abstractions.Services;
using CreatorIntelligence.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CreatorIntelligence.Infrastructure.Services;

public class CampaignAnalysisQueryService
    : ICampaignAnalysisQueryService
{
    private readonly CreatorIntelligenceDbContext _context;

    public CampaignAnalysisQueryService(
        CreatorIntelligenceDbContext context)
    {
        _context = context;
    }

    public async Task<object?> GetLatestAnalysisAsync(
        CancellationToken cancellationToken = default)
    {
        var analysis = await _context.CampaignAnalysisResults
            .AsNoTracking()
            .Include(a => a.Creator)
            .Include(a => a.Campaign)
            .Include(a => a.Evidence)
            .OrderByDescending(a => a.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (analysis == null)
            return null;

        return new
        {
            analysis.Id,
            analysis.AnalysisStatus,
            analysis.CreatedAt,

            Creator = new
            {
                analysis.Creator.Id,
                analysis.Creator.FullName,
                analysis.Creator.Email
            },

            Campaign = new
            {
                analysis.Campaign.Id,
                analysis.Campaign.CampaignName,
                analysis.Campaign.ProductName,
                analysis.Campaign.CampaignObjective,
                analysis.Campaign.TargetAudience
            },

            analysis.CreatorProfileMarkdown,
            analysis.CampaignIdeasMarkdown,

            Evidence = analysis.Evidence.Select(e => new
            {
                e.Id,
                e.VideoName,
                e.VideoFile,
                e.RequestedStart,
                e.RequestedEnd,
                e.VideoDuration,
                e.VerificationStatus,
                e.ValidationErrorsJson,
                e.TranscriptSegmentsJson
            })
        };
    }
}