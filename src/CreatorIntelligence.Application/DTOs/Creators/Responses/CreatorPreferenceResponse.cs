using System;
using System.Collections.Generic;
using System.Text;

namespace CreatorIntelligence.Application.DTOs.Creators.Responses;

public class CreatorPreferenceResponse
{
    public string PreferenceType { get; set; } = string.Empty;

    public string PreferenceValue { get; set; } = string.Empty;
}