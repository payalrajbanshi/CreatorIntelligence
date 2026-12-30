
using System.Text.Json;
using System.Text.Json.Serialization;
using CreatorIntelligence.Application.Abstractions.Services;
using CreatorIntelligence.Domain.Entities;
using CreatorIntelligence.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CreatorIntelligence.Infrastructure.Services;

public class CampaignAnalysisService : ICampaignAnalysisService
{
    private readonly HttpClient _httpClient;
    private readonly CreatorIntelligenceDbContext _context;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public CampaignAnalysisService(
        HttpClient httpClient,
        CreatorIntelligenceDbContext context)
    {
        _httpClient = httpClient;
        _context = context;
    }

    public async Task AnalyzeAndSaveAsync(
        CancellationToken cancellationToken = default)
    {
        // 1. Get results from the Python AI service.
        var profile = await _httpClient.GetStringAsync(
            "/creator/profile", cancellationToken);

        var ideas = await _httpClient.GetStringAsync(
            "/campaign/ideas", cancellationToken);

        var evidenceJson = await _httpClient.GetStringAsync(
            "/campaign/evidence", cancellationToken);

        var evidenceResponse =
            JsonSerializer.Deserialize<EvidenceResponse>(
                evidenceJson, JsonOptions)
            ?? throw new InvalidOperationException(
                "Invalid evidence response from Python.");

        // 2. Find or automatically create the demo creator.
        var creator = await _context.Creators.FirstOrDefaultAsync(
            c => c.Email == "demo.creator@creatorintelligence.local",
            cancellationToken);

        if (creator == null)
        {
            creator = new Creator
            {
                FullName = "Demo Creator",
                Email = "demo.creator@creatorintelligence.local",
                Username = "demo_creator",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Creators.Add(creator);
        }

        // 3. Find or automatically create the demo campaign.
        var campaign = await _context.Campaigns.FirstOrDefaultAsync(
            c => c.CampaignName == "Student Budgeting App Prototype",
            cancellationToken);

        if (campaign == null)
        {
            campaign = new Campaign
            {
                CampaignName = "Student Budgeting App Prototype",
                BrandName = "Prototype Brand",
                ProductName = "Student Budgeting App",
                Description = "A budgeting app for university students.",
                CampaignObjective =
                    "Encourage university students to download and try the app.",
                TargetAudience =
                    "University students aged 18-25.",
                Status = "Draft",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                KeyMessagesJson = JsonSerializer.Serialize(new[]
                {
                    "Track daily expenses easily",
                    "Set monthly budgets",
                    "Understand where your money goes",
                    "Build better saving habits"
                }),
                RequiredDeliverablesJson = JsonSerializer.Serialize(new[]
                {
                    "One short-form vertical video",
                    "Duration between 30 and 60 seconds",
                    "Clear demonstration of the app",
                    "Call to action encouraging downloads"
                }),
                RestrictionsJson = JsonSerializer.Serialize(new[]
                {
                    "Do not promise guaranteed financial results",
                    "Do not make unsupported claims",
                    "Keep the content educational and relatable"
                })
            };

            _context.Campaigns.Add(campaign);
        }

        // 4. Create the analysis record.
        var analysis = new CampaignAnalysisResult
        {
            Creator = creator,
            Campaign = campaign,
            CreatorProfileMarkdown = profile,
            CampaignIdeasMarkdown = ideas,
            AnalysisStatus = "Completed"
        };

        // 5. Save all verified and invalid evidence records.
        foreach (var item in evidenceResponse.Evidence)
        {
            analysis.Evidence.Add(new CampaignEvidence
            {
                AnalysisResult = analysis,
                VideoName = item.Video ?? "Unknown",
                VideoFile = item.VideoFile,
                RequestedStart = item.RequestedStart,
                RequestedEnd = item.RequestedEnd,
                VideoDuration = item.VideoDuration,
                VerificationStatus =
                    string.Equals(
                        item.Status,
                        "verified",
                        StringComparison.OrdinalIgnoreCase)
                        ? "Verified"
                        : "Invalid",
                ValidationErrorsJson =
                    JsonSerializer.Serialize(item.ValidationErrors),
                TranscriptSegmentsJson =
                    JsonSerializer.Serialize(item.TranscriptSegments)
            });
        }

        // 6. Save everything to SQL Server.
        _context.CampaignAnalysisResults.Add(analysis);

        await _context.SaveChangesAsync(cancellationToken);
    }

    private class EvidenceResponse
    {
        [JsonPropertyName("evidence")]
        public List<EvidenceItem> Evidence { get; set; } = new();
    }

    private class EvidenceItem
    {
        [JsonPropertyName("video")]
        public string? Video { get; set; }

        [JsonPropertyName("requested_start")]
        public double RequestedStart { get; set; }

        [JsonPropertyName("requested_end")]
        public double RequestedEnd { get; set; }

        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("validation_errors")]
        public List<string> ValidationErrors { get; set; } = new();

        [JsonPropertyName("transcript_segments")]
        public List<JsonElement> TranscriptSegments { get; set; } = new();

        [JsonPropertyName("video_file")]
        public string? VideoFile { get; set; }

        [JsonPropertyName("video_duration")]
        public double? VideoDuration { get; set; }
    }
}
