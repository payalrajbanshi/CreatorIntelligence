namespace CreatorIntelligence.Application.DTOs.Creators.Requests;

public class UpdateCreatorProfileRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string ExperienceLevel { get; set; } = string.Empty;
    public string? PreferredFormat { get; set; }
}