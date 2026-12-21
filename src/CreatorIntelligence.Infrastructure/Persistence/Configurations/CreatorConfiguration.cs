
using CreatorIntelligence.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreatorIntelligence.Infrastructure.Persistence.Configurations;

public class CreatorConfiguration : IEntityTypeConfiguration<Creator>
{
    public void Configure(EntityTypeBuilder<Creator> builder)
    {
        builder.ToTable("Creators");

        builder.HasKey(c => c.Id)
            .HasName("PK_Creators");

        builder.Property(c => c.Id)
            .HasColumnType("uniqueidentifier")
            .HasDefaultValueSql("NEWSEQUENTIALID()");

        builder.Property(c => c.FullName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(c => c.Email)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(c => c.Username)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.CreatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired(false);

        builder.HasIndex(c => c.Email)
            .IsUnique()
            .HasDatabaseName("UQ_Creators_Email");

        builder.HasIndex(c => c.Username)
            .IsUnique()
            .HasDatabaseName("UQ_Creators_Username");

        builder.HasMany(c => c.Niches)
            .WithOne(n => n.Creator)
            .HasForeignKey(n => n.CreatorId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.ContentStyles)
            .WithOne(s => s.Creator)
            .HasForeignKey(s => s.CreatorId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.Preferences)
            .WithOne(p => p.Creator)
            .HasForeignKey(p => p.CreatorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
