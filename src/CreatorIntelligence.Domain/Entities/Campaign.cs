using System;
using System.Collections.Generic;
using System.Text;
namespace CreatorIntelligence.Domain.Entities;
public class Campaign
{
    public Guid Id { get; set; }

    public string CampaignName { get; set; } = string.Empty;

    public string BrandName { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? CampaignObjective { get; set; }

    public string? TargetAudience { get; set; }

    public string Status { get; set; } = "Draft";

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
    public string KeyMessagesJson { get; set; } = "[]";

    public string RequiredDeliverablesJson { get; set; } = "[]";

    public string RestrictionsJson { get; set; } = "[]";
}
