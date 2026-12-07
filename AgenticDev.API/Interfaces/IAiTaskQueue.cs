using System;
using AgenticDevTeam.Api.Models;

namespace AgenticDev.API.Interfaces;

public interface IAiTaskQueue
{
    ValueTask EnqueueAsync(
        Guid taskId,
        CancellationToken cancellationToken = default);

    ValueTask<Guid> DequeueAsync(
        CancellationToken cancellationToken);
}
