
using AgenticDev.API.Agents.Developer;
using AgenticDev.API.Agents.Reviewer;
using AgenticDev.API.Data;
using AgenticDev.API.Interfaces;
using AgenticDevTeam.Api.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Text.Json;

namespace AgenticDev.API.Services;

public class AgentOrchestrator : IAgentOrchestrator
{
    private readonly ILogger<AgentOrchestrator> _logger;
    private readonly IPlannerAgent _plannerAgent;
    private readonly AgenticDevDbContext _dbContext;
    private readonly IDeveloperAgent _developerAgent;
    private readonly IReviewerAgent _reviewerAgent;

    public AgentOrchestrator(
        ILogger<AgentOrchestrator> logger,
        IPlannerAgent plannerAgent,
        AgenticDevDbContext dbContext,
    IDeveloperAgent developerAgent,
    IReviewerAgent reviewerAgent)
    {
        _logger = logger;
        _plannerAgent = plannerAgent;
        _dbContext = dbContext;
        _developerAgent = developerAgent;
        _reviewerAgent = reviewerAgent;
    }

    public async Task ProcessTaskAsync(
        Guid taskId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Starting orchestration for task {TaskId}",
            taskId);

        var task = await _dbContext.AiTasks.FindAsync(
            new object[] { taskId },
            cancellationToken);

        if (task is null)
        {
            _logger.LogWarning(
                "Task {TaskId} not found in the database. Skipping orchestration.",
                taskId);

            return;
        }

        switch (task.Status)
        {
            case AiTaskStatus.Pending:
                await RunPlannerAsync(task, cancellationToken);
                break;

            case AiTaskStatus.Developing:
                await RunDeveloperAsync(task, cancellationToken);
                await RunReviewerAsync(task, cancellationToken);
                break;

            default:
                _logger.LogWarning(
                    "Task {TaskId} has an unexpected status: {Status}. No action taken.",
                    task.Id,
                    task.Status);
                break;
        }
    }

    private async Task RunPlannerAsync(
        AiTask task,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Starting Planner for task {TaskId}",
            task.Id);

        task.Status = AiTaskStatus.Planning;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var plan = await _plannerAgent.CreatePlanAsync(
            task,
            cancellationToken);

        task.Plan = plan;
        task.Status = AiTaskStatus.AwaitingApproval;

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Planner finished for task {TaskId}.",
            task.Id);
    }

    private async Task RunDeveloperAsync(
        AiTask task,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Starting Developer for task {TaskId}",
            task.Id);

        if (string.IsNullOrWhiteSpace(task.Plan))
        {
            throw new InvalidOperationException(
                $"Task {task.Id} has no approved plan.");
        }

        var result = await _developerAgent.ExecuteAsync(
            task.ProjectPath,
            task.Description,
            task.Plan,
            cancellationToken);

        task.DeveloperSummary = result.Summary;
        task.DeveloperChanges = JsonSerializer.Serialize(result.Changes);
        task.DeveloperCompletedAt = DateTime.UtcNow;

        
        task.Status = AiTaskStatus.Reviewing;

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Developer finished for task {TaskId}. Changes: {ChangesCount}",
            task.Id,
            result.Changes.Count);
    }

    private async Task RunReviewerAsync(
        AiTask task,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Starting Reviewer for task {TaskId}",
            task.Id);

        if (string.IsNullOrWhiteSpace(task.Plan))
        {
            throw new InvalidOperationException(
                $"Task {task.Id} has no plan.");
        }

        var changes = string.IsNullOrWhiteSpace(task.DeveloperChanges)
            ? new List<string>()
            : JsonSerializer.Deserialize<List<string>>(
                task.DeveloperChanges) ?? new List<string>();

        task.Status = AiTaskStatus.Reviewing;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var result = await _reviewerAgent.ReviewAsync(
            task.ProjectPath,
            task.Description,
            task.Plan,
            task.DeveloperSummary ?? string.Empty,
            changes,
            cancellationToken);

        task.ReviewApproved = result.ReviewApproved;
        task.IsBuildSuccess = result.IsBuildSuccess;
        task.ReviewSummary = result.Summary;
        task.ReviewIssues = JsonSerializer.Serialize(result.Issues);
        task.ReviewedAt = DateTime.UtcNow;

        task.Status = result.ReviewApproved && result.IsBuildSuccess
            ? AiTaskStatus.Completed
            : AiTaskStatus.Failed;

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Reviewer finished for task {TaskId}. Approved: {Approved}. Issues: {IssuesCount}",
            task.Id,
            result.ReviewApproved,
            result.Issues.Count);
    }

}
