namespace CreatorIntelligence.Application.DTOs.Creators.Responses;

public class CreatorRegistrationResponse
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string ExperienceLevel { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
