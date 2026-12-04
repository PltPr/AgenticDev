using System;
using AgenticDev.API.Interfaces;
using AgenticDevTeam.Api.Models;
using Microsoft.Agents.AI;

namespace AgenticDev.API.Agents;

public class PlannerAgent : IPlannerAgent
{
    private readonly ILogger<PlannerAgent> _logger;
    private readonly AIAgent _agent;
    public PlannerAgent(ILogger<PlannerAgent> logger, AIAgent agent)
    {
        _logger = logger;
        _agent = agent;
    }
    public async Task<string> CreatePlanAsync(AiTask task, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Planner started for task {TaskId}",
            task.Id);

        var prompt = $"""
            Przygotuj plan realizacji następującego zadania.

            Opis zadania:
            {task.Description}

            Ścieżka projektu:
            {task.ProjectPath}

            Przygotuj konkretny plan implementacji.
            """;

        var response = await _agent.RunAsync(
            prompt,
            cancellationToken: cancellationToken);

        return response.ToString();
    }
}
