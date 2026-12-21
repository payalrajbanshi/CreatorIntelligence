
namespace CreatorIntelligence.Domain.Entities;

public class CreatorContentStyle
{
    public Guid Id { get; set; }

    public Guid CreatorId { get; set; }

    public string StyleName { get; set; } = string.Empty;

    
    public Creator Creator { get; set; } = null!;
}
