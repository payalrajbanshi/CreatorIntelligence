namespace CreatorIntelligence.Application.DTOs.Creators.Requests;

public class RegisterCreatorRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string ExperienceLevel { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? PreferredFormat { get; set; }

    public List<string> Niches { get; set; } = new();
    public List<string> ContentStyles { get; set; } = new();
}