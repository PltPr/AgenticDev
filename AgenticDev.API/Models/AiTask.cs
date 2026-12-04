using System;

namespace AgenticDevTeam.Api.Models;

public class AiTask
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Description { get; set; } = string.Empty;

    public string ProjectPath { get; set; } = string.Empty;

    public AiTaskStatus Status { get; set; } = AiTaskStatus.Pending;

    public string? Plan { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? CompletedAt { get; set; }
}
