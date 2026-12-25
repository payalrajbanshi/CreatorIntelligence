using System;
using System.Collections.Generic;
using System.Text;

namespace CreatorIntelligence.Application.DTOs.Creators.Requests;

public class UpdateCreatorNichesRequest
{
    public List<string> Niches { get; set; } = new();
}
