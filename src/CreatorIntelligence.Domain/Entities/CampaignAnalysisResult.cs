
namespace CreatorIntelligence.Domain.Entities;

public class CampaignAnalysisResult
{
    public Guid Id { get; set; }

    public Guid CampaignId { get; set; }

    public Guid CreatorId { get; set; }

    public string? CreatorProfileMarkdown { get; set; }

    public string? CampaignIdeasMarkdown { get; set; }

    public string AnalysisStatus { get; set; } = "Completed";

    public DateTime CreatedAt { get; set; }

    public Campaign Campaign { get; set; } = null!;

    public Creator Creator { get; set; } = null!;

    public ICollection<CampaignEvidence> Evidence { get; set; }
        = new List<CampaignEvidence>();
}
