using System;
using AgenticDev.API.Dtos.Tasks;
using AgenticDevTeam.Api.Models;

namespace AgenticDev.API.Helpers.Mappers;

public static class TaskMappers
{
    public static AiTaskResponseDto taskToResponseDto(this AiTask task)
    {

        return new AiTaskResponseDto
        {
            Id = task.Id,
            Description = task.Description,
            ProjectPath = task.ProjectPath,
            Status = task.Status,
            Plan = task.Plan,
            CreatedAt = task.CreatedAt
        };
    }
    public static AiTask requestToTask(this CreateAiTaskRequestDto request)
    {
        return new AiTask
        {
            Description = request.Description,
            ProjectPath = request.ProjectPath,
            Status = AiTaskStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

}
