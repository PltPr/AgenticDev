using System;
using AgenticDev.API.Data;
using AgenticDev.API.Interfaces;
using AgenticDevTeam.Api.Models;
using Microsoft.Extensions.Logging;

namespace AgenticDev.API.Services;

public class AgentOrchestrator : IAgentOrchestrator
{
    private readonly ILogger<AgentOrchestrator> _logger;
    private readonly IPlannerAgent _plannerAgent;
    private readonly AgenticDevDbContext _dbContext;

    public AgentOrchestrator(ILogger<AgentOrchestrator> logger, IPlannerAgent plannerAgent, AgenticDevDbContext dbContext)
    {
        _logger=logger;
        _plannerAgent = plannerAgent;
        _dbContext = dbContext;
    }
    public async Task ProcessTaskAsync(AiTask task, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Starting orchestration for task {TaskId}",
            task.Id);

        switch(task.Status)
        {
            case AiTaskStatus.Pending:
                await RunPlannerAsync(task, cancellationToken);
                break;

            case AiTaskStatus.Developing:
                _logger.LogInformation(
                    "Task {TaskId} is already in Developing status. No further action required.",
                    task.Id);
                break;
            default:
                _logger.LogWarning(
                    "Task {TaskId} has an unexpected status: {Status}. No action taken.",
                    task.Id,
                    task.Status);
                break;
        }

        task.Status = AiTaskStatus.Planning;

        await _dbContext.SaveChangesAsync(cancellationToken);

    var plan = await _plannerAgent.CreatePlanAsync(
        task,
        cancellationToken);

    task.Plan = plan;
    task.Status = AiTaskStatus.AwaitingApproval;

    await _dbContext.SaveChangesAsync(cancellationToken);
    

    _logger.LogInformation(
        "Planner finished for task {TaskId}. Plan: {Plan}",
        task.Id,
        plan);

        await Task.CompletedTask;
    }

    private async Task RunPlannerAsync(AiTask task, CancellationToken cancellationToken)
    {
        task.Status = AiTaskStatus.Planning;
        await _dbContext.SaveChangesAsync(cancellationToken);

        var plan = await _plannerAgent.CreatePlanAsync(
            task,
            cancellationToken);

        task.Plan = plan;
        task.Status = AiTaskStatus.AwaitingApproval;

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Planner finished for task {TaskId}. Plan: {Plan}",
            task.Id,
            plan);
    }
}
