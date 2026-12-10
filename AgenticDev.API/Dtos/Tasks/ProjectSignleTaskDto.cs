using System;
using AgenticDevTeam.Api.Models;

namespace AgenticDev.API.Dtos.Tasks;

public class ProjectSignleTaskDto
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public AiTaskStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
