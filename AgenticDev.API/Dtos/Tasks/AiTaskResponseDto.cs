using System;
using AgenticDevTeam.Api.Models;

namespace AgenticDev.API.Dtos.Tasks;

public class AiTaskResponseDto
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ProjectPath { get; set; } = string.Empty;
    public AiTaskStatus Status { get; set; }
    public string? Plan { get; set; }
    public DateTime CreatedAt { get; set; }
}
