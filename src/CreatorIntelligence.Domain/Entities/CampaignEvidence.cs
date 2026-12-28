
namespace CreatorIntelligence.Domain.Entities;

public class CampaignEvidence
{
    public Guid Id { get; set; }

    public Guid AnalysisResultId { get; set; }

    public string VideoName { get; set; } = string.Empty;

    public string? VideoFile { get; set; }

    public double RequestedStart { get; set; }

    public double RequestedEnd { get; set; }

    public double? VideoDuration { get; set; }

    public string VerificationStatus { get; set; } = "Invalid";

    public string? ValidationErrorsJson { get; set; }

    public string? TranscriptSegmentsJson { get; set; }

    public DateTime CreatedAt { get; set; }

    public CampaignAnalysisResult AnalysisResult { get; set; } = null!;
}
