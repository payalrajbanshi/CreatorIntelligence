
using CreatorIntelligence.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreatorIntelligence.Infrastructure.Persistence.Configurations;

public class CreatorNicheConfiguration : IEntityTypeConfiguration<CreatorNiche>
{
    public void Configure(EntityTypeBuilder<CreatorNiche> builder)
    {
        builder.ToTable("CreatorNiches");

        builder.HasKey(n => n.Id)
            .HasName("PK_CreatorNiches");

        builder.Property(n => n.Id)
            .HasColumnType("uniqueidentifier")
            .HasDefaultValueSql("NEWSEQUENTIALID()");

        builder.Property(n => n.CreatorId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(n => n.NicheName)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(n => new { n.CreatorId, n.NicheName })
            .IsUnique()
            .HasDatabaseName("UQ_CreatorNiches_Creator_Niche");

        builder.HasOne(n => n.Creator)
            .WithMany(c => c.Niches)
            .HasForeignKey(n => n.CreatorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
