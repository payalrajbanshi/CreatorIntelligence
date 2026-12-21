
using CreatorIntelligence.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreatorIntelligence.Infrastructure.Persistence.Configurations;

public class CreatorContentStyleConfiguration
    : IEntityTypeConfiguration<CreatorContentStyle>
{
    public void Configure(EntityTypeBuilder<CreatorContentStyle> builder)
    {
        builder.ToTable("CreatorContentStyles");

        builder.HasKey(s => s.Id)
            .HasName("PK_CreatorContentStyles");

        builder.Property(s => s.Id)
            .HasColumnType("uniqueidentifier")
            .HasDefaultValueSql("NEWSEQUENTIALID()");

        builder.Property(s => s.CreatorId)
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(s => s.StyleName)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(s => new { s.CreatorId, s.StyleName })
            .IsUnique()
            .HasDatabaseName("UQ_CreatorContentStyles_Creator_Style");

        builder.HasOne(s => s.Creator)
            .WithMany(c => c.ContentStyles)
            .HasForeignKey(s => s.CreatorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
