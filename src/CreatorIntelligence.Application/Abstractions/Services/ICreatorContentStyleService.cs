using System;
using System.Collections.Generic;
using System.Text;

namespace CreatorIntelligence.Application.Abstractions.Services;

public interface ICreatorContentStyleService
{
    Task<IReadOnlyList<string>?> GetContentStylesAsync(
        Guid creatorId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>?> UpdateContentStylesAsync(
        Guid creatorId,
        IReadOnlyList<string> contentStyles,
        CancellationToken cancellationToken = default);
}