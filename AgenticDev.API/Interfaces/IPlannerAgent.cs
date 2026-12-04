using System;
using AgenticDevTeam.Api.Models;

namespace AgenticDev.API.Interfaces;

public interface IPlannerAgent
{
    Task<string> CreatePlanAsync(
        AiTask task,
        CancellationToken cancellationToken = default);
}
