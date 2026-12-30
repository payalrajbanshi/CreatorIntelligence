
using CreatorIntelligence.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreatorIntelligence.Infrastructure.Persistence.Configurations;

public class CampaignAnalysisResultConfiguration
    : IEntityTypeConfiguration<CampaignAnalysisResult>
{
    public void Configure(EntityTypeBuilder<CampaignAnalysisResult> builder)
    {
        builder.ToTable("CampaignAnalysisResults");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnType("uniqueidentifier")
            .HasDefaultValueSql("NEWSEQUENTIALID()");

        builder.Property(x => x.CreatorProfileMarkdown)
            .HasColumnType("nvarchar(max)");

        builder.Property(x => x.CampaignIdeasMarkdown)
            .HasColumnType("nvarchar(max)");

        builder.Property(x => x.AnalysisStatus)
            .HasMaxLength(30)
            .IsRequired()
            .HasDefaultValue("Completed");

        builder.Property(x => x.CreatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne(x => x.Campaign)
            .WithMany()
            .HasForeignKey(x => x.CampaignId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Creator)
            .WithMany()
            .HasForeignKey(x => x.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Evidence)
            .WithOne(x => x.AnalysisResult)
            .HasForeignKey(x => x.AnalysisResultId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.CreatorId);

        builder.HasIndex(x => x.CampaignId);
    }
}
