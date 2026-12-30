
using CreatorIntelligence.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreatorIntelligence.Infrastructure.Persistence.Configurations;

public class CampaignConfiguration : IEntityTypeConfiguration<Campaign>
{
    public void Configure(EntityTypeBuilder<Campaign> builder)
    {
        builder.ToTable("Campaigns");

        builder.HasKey(c => c.Id)
            .HasName("PK_Campaigns");

        builder.Property(c => c.Id)
            .HasColumnType("uniqueidentifier")
            .HasDefaultValueSql("NEWSEQUENTIALID()");

        builder.Property(c => c.CampaignName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(c => c.BrandName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(c => c.ProductName)
            .HasColumnName("ProductName")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(c => c.Description)
            .HasColumnType("nvarchar(max)");

        builder.Property(c => c.CampaignObjective)
            .HasColumnName("CampaignObjective")
            .HasMaxLength(1000);

        builder.Property(c => c.TargetAudience)
            .HasMaxLength(500);

        builder.Property(c => c.Status)
            .HasMaxLength(30)
            .IsRequired()
            .HasDefaultValue("Draft");

        builder.Property(c => c.StartDate)
            .HasColumnType("date");

        builder.Property(c => c.EndDate)
            .HasColumnType("date");

        builder.Property(c => c.CreatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(c => c.UpdatedAt)
            .HasColumnType("datetime2");

        builder.HasIndex(c => c.Status)
            .HasDatabaseName("IX_Campaigns_Status");

        builder.HasIndex(c => c.CreatedAt)
            .HasDatabaseName("IX_Campaigns_CreatedAt");


        builder.Property(c => c.KeyMessagesJson)
    .HasColumnType("nvarchar(max)")
    .IsRequired();

        builder.Property(c => c.RequiredDeliverablesJson)
            .HasColumnType("nvarchar(max)")
            .IsRequired();

        builder.Property(c => c.RestrictionsJson)
            .HasColumnType("nvarchar(max)")
            .IsRequired();
    }
}
