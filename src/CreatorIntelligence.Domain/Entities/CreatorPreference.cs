
namespace CreatorIntelligence.Domain.Entities;

public class CreatorPreference
{
    public Guid Id { get; set; }

    public Guid CreatorId { get; set; }

    public string PreferenceType { get; set; } = string.Empty;

    public string PreferenceValue { get; set; } = string.Empty;

    
    public Creator Creator { get; set; } = null!;
}
