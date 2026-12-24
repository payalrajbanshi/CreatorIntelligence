namespace CreatorIntelligence.Application.DTOs.Creators.Responses;

public class CreatorDetailsResponse
{
    public Guid Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public CreatorProfileResponse? Profile { get; set; }

    public List<string> Niches { get; set; } = new();

    public List<string> ContentStyles { get; set; } = new();

    public List<CreatorPreferenceResponse> Preferences { get; set; } = new();

    public DateTime CreatedAt { get; set; }
}

public class CreatorProfileResponse
{
    public string? Bio { get; set; }

    public string ExperienceLevel { get; set; } = string.Empty;

    public string? PreferredFormat { get; set; }
}

public class CreatorPreferenceResponse
{
    public string PreferenceType { get; set; } = string.Empty;

    public string PreferenceValue { get; set; } = string.Empty;
}