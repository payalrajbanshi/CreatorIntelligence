using System;
using System.Collections.Generic;
using System.Text;

namespace CreatorIntelligence.Application.Abstractions.Services;

public interface ICreatorNicheService
{
    Task<List<string>?> GetNichesAsync(
        Guid creatorId,
        CancellationToken cancellationToken = default);

    Task<List<string>?> UpdateNichesAsync(
        Guid creatorId,
        List<string> niches,
        CancellationToken cancellationToken = default);
}
