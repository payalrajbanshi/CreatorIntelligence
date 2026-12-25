using System;
using System.Collections.Generic;
using System.Text;

namespace CreatorIntelligence.Application.DTOs.Creators.Requests;

public class UpdateCreatorContentStylesRequest
{
    public List<string> ContentStyles { get; set; } = new();
}