using System;
using AgenticDev.API.Data;
using AgenticDev.API.Dtos.Tasks;
using AgenticDev.API.Interfaces;
using AgenticDevTeam.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenticDev.API.Services;

public class AiTaskService : IAiTaskService
{
    private readonly IAiTaskQueue _taskQueue;
    private readonly AgenticDevDbContext _dbContext;
    public AiTaskService(IAiTaskQueue taskQueue, AgenticDevDbContext dbContext)
    {
        _taskQueue = taskQueue;
        _dbContext = dbContext;
    }

    public async Task<bool> ApproveTaskAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var task = await _dbContext.AiTasks.FindAsync(id, cancellationToken);

        if (task is null ||
        task.Status != AiTaskStatus.AwaitingApproval)
        {
            return false;
        }
        task.Status = AiTaskStatus.Developing;
        await _dbContext.SaveChangesAsync(cancellationToken);
        await _taskQueue.EnqueueAsync(id, cancellationToken);
        return true;
    }

    public async Task<AiTask> CreateTaskAsync(string description, string projectPath, CancellationToken cancellationToken = default)
    {
        var task = new AiTask
        {
            Id = Guid.NewGuid(),
            Description = description,
            ProjectPath = projectPath,
            Status = AiTaskStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.AiTasks.Add(task);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _taskQueue.EnqueueAsync(task.Id, cancellationToken);
        return task;
    }

    public async Task<List<ProjectTasksResponseDto>> GetProjectsAsync(CancellationToken cancellationToken = default)
    {
        var tasks = await _dbContext.AiTasks.AsNoTracking().OrderByDescending(t => t.CreatedAt).ToListAsync(cancellationToken);
        return tasks.GroupBy(t=>t.ProjectPath)
            .Select(group => new ProjectTasksResponseDto
            {
                ProjectPath = group.Key,
                Tasks = group.Select(t=> new ProjectSignleTaskDto
                {
                    Id = t.Id,
                    Description = t.Description,
                    Status = t.Status,
                    CreatedAt = t.CreatedAt
                }).ToList()
            }).ToList();
    }

    public async Task<AiTask?> GetTaskByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var task = await _dbContext.AiTasks.FindAsync(id, cancellationToken);
        

        return task;
    }

    public async Task<bool> RejectTaskAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var task = await _dbContext.AiTasks.FindAsync(id, cancellationToken);

        if (task is null ||
        task.Status != AiTaskStatus.AwaitingApproval)
        {
            return false;
        }
        task.Status = AiTaskStatus.Rejected;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

}
