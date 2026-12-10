using System;
using AgenticDevTeam.Api.Models;

namespace AgenticDev.API.Dtos.Tasks;

public class ProjectTasksResponseDto
{
    public string ProjectPath { get; set; } = string.Empty;
    public List<ProjectSignleTaskDto> Tasks { get; set; } = new List<ProjectSignleTaskDto>();
}
