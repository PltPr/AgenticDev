using System;
using AgenticDev.API.Dtos.Tasks;
using AgenticDevTeam.Api.Models;

namespace AgenticDev.API.Interfaces;

public interface IAiTaskService
{
    Task<AiTask> CreateTaskAsync(
        string description,
        string projectPath,
        CancellationToken cancellationToken = default);

    Task<AiTask?> GetTaskByIdAsync(
    Guid id,
    CancellationToken cancellationToken = default);

    Task<bool> ApproveTaskAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> RejectTaskAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<List<ProjectTasksResponseDto>> GetProjectsAsync(CancellationToken cancellationToken = default);
}
