using System;
using System.Collections.Generic;
using System.Text;

namespace CreatorIntelligence.Application.DTOs.Creators.Requests;

public class UpdateCreatorPreferencesRequest
{
    public List<CreatorPreferenceRequest> Preferences { get; set; } = new();
}

public class CreatorPreferenceRequest
{
    public string PreferenceType { get; set; } = string.Empty;

    public string PreferenceValue { get; set; } = string.Empty;
}
