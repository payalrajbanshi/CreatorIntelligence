
namespace CreatorIntelligence.Domain.Entities;

public class Creator
{
    public Guid Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public CreatorProfile? Profile { get; set; }

    public ICollection<CreatorNiche> Niches { get; set; }
        = new List<CreatorNiche>();

    public ICollection<CreatorContentStyle> ContentStyles { get; set; }
        = new List<CreatorContentStyle>();

    public ICollection<CreatorPreference> Preferences { get; set; }
        = new List<CreatorPreference>();
}
