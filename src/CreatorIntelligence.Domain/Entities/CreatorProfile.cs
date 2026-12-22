
namespace CreatorIntelligence.Domain.Entities;

public class CreatorProfile
{
    public Guid Id { get; set; }

    public Guid CreatorId { get; set; }

    public string? Bio { get; set; }

    public string? ExperienceLevel { get; set; }

    public string? PreferredFormat { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    
    public Creator Creator { get; set; } = null!;
}
