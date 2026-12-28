
using CreatorIntelligence.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreatorIntelligence.Infrastructure.Persistence.Configurations;

public class CampaignEvidenceConfiguration
    : IEntityTypeConfiguration<CampaignEvidence>
{
    public void Configure(EntityTypeBuilder<CampaignEvidence> builder)
    {
        builder.ToTable("CampaignEvidence");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnType("uniqueidentifier")
            .HasDefaultValueSql("NEWSEQUENTIALID()");

        builder.Property(x => x.VideoName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.VideoFile)
            .HasMaxLength(500);

        builder.Property(x => x.RequestedStart)
            .HasColumnType("float")
            .IsRequired();

        builder.Property(x => x.RequestedEnd)
            .HasColumnType("float")
            .IsRequired();

        builder.Property(x => x.VideoDuration)
            .HasColumnType("float");

        builder.Property(x => x.VerificationStatus)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.ValidationErrorsJson)
            .HasColumnType("nvarchar(max)");

        builder.Property(x => x.TranscriptSegmentsJson)
            .HasColumnType("nvarchar(max)");

        builder.Property(x => x.CreatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(x => x.AnalysisResultId);
    }
}
