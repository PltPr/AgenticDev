using System;
using AgenticDevTeam.Api.Models;

namespace AgenticDev.API.Interfaces;

public interface IAiTaskQueue
{
    ValueTask EnqueueAsync(
        AiTask task,
        CancellationToken cancellationToken = default);

    ValueTask<AiTask> DequeueAsync(
        CancellationToken cancellationToken);
}
