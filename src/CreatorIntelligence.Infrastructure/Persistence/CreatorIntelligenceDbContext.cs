
using CreatorIntelligence.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CreatorIntelligence.Infrastructure.Persistence;

public class CreatorIntelligenceDbContext : DbContext
{
    public CreatorIntelligenceDbContext(
        DbContextOptions<CreatorIntelligenceDbContext> options)
        : base(options)
    {
    }

    public DbSet<Creator> Creators => Set<Creator>();

    public DbSet<CreatorProfile> CreatorProfiles => Set<CreatorProfile>();

    public DbSet<CreatorNiche> CreatorNiches => Set<CreatorNiche>();

    public DbSet<CreatorContentStyle> CreatorContentStyles =>
        Set<CreatorContentStyle>();

    public DbSet<CreatorPreference> CreatorPreferences =>
        Set<CreatorPreference>();

    public DbSet<CampaignAnalysisResult> CampaignAnalysisResults =>
    Set<CampaignAnalysisResult>();

    public DbSet<CampaignEvidence> CampaignEvidence =>
        Set<CampaignEvidence>();

    public DbSet<Campaign> Campaigns => Set<Campaign>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(CreatorIntelligenceDbContext).Assembly);

    }
}
