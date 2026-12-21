
namespace CreatorIntelligence.Domain.Entities;

public class CreatorNiche
{
    public Guid Id { get; set; }

    public Guid CreatorId { get; set; }

    public string NicheName { get; set; } = string.Empty;

  
    public Creator Creator { get; set; } = null!;
}
