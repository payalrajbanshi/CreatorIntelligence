
using CreatorIntelligence.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreatorIntelligence.Infrastructure.Persistence.Configurations;

public class CreatorProfileConfiguration
    : IEntityTypeConfiguration<CreatorProfile>
{
    public void Configure(EntityTypeBuilder<CreatorProfile> builder)
    {
        builder.ToTable("CreatorProfiles", table =>
        {
            table.HasCheckConstraint(
                "CK_CreatorProfiles_ExperienceLevel",
                "[ExperienceLevel] IN ('Beginner', 'Intermediate', 'Experienced')");
        });

        builder.HasKey(p => p.Id)
            .HasName("PK_CreatorProfiles");

        builder.Property(p => p.Id)
            .HasColumnType("uniqueidentifier")
            .HasDefaultValueSql("NEWSEQUENTIALID()");

        builder.Property(p => p.CreatorId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(p => p.Bio)
            .HasMaxLength(1000)
            .IsRequired(false);

        builder.Property(p => p.ExperienceLevel)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(p => p.PreferredFormat)
            .HasMaxLength(50)
            .IsRequired(false);

        builder.Property(p => p.CreatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(p => p.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired(false);

        builder.HasIndex(p => p.CreatorId)
            .IsUnique()
            .HasDatabaseName("UQ_CreatorProfiles_CreatorId");

        builder.HasOne(p => p.Creator)
            .WithOne(c => c.Profile)
            .HasForeignKey<CreatorProfile>(p => p.CreatorId)
            .OnDelete(DeleteBehavior.Cascade);


    }
}
