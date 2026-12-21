
using CreatorIntelligence.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreatorIntelligence.Infrastructure.Persistence.Configurations;

public class CreatorPreferenceConfiguration
    : IEntityTypeConfiguration<CreatorPreference>
{
    public void Configure(EntityTypeBuilder<CreatorPreference> builder)
    {
        builder.ToTable("CreatorPreferences");

        builder.HasKey(p => p.Id)
            .HasName("PK_CreatorPreferences");

        builder.Property(p => p.Id)
            .HasColumnType("uniqueidentifier")
            .HasDefaultValueSql("NEWSEQUENTIALID()");

        builder.Property(p => p.CreatorId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(p => p.PreferenceType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(p => p.PreferenceValue)
            .HasMaxLength(500)
            .IsRequired();

        builder.HasIndex(p => new
        {
            p.CreatorId,
            p.PreferenceType,
            p.PreferenceValue
        })
            .IsUnique()
            .HasDatabaseName("UQ_CreatorPreferences_Creator_Preference");

        builder.HasOne(p => p.Creator)
            .WithMany(c => c.Preferences)
            .HasForeignKey(p => p.CreatorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
