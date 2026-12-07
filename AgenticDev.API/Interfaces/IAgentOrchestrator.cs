using System;
using AgenticDevTeam.Api.Models;

namespace AgenticDev.API.Interfaces;

public interface IAgentOrchestrator
{
    Task ProcessTaskAsync(
        Guid taskId,
        CancellationToken cancellationToken = default);
}
