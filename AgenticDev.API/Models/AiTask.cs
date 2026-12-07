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

    public DateTime? PlannedCompletedAt { get; set; }

    public string? DeveloperSummary { get; set; }

    public string? DeveloperChanges { get; set; }

    public DateTime? DeveloperCompletedAt { get; set; }
    public bool? ReviewApproved { get; set; }
    public bool? IsBuildSuccess { get; set; }

    public string? ReviewSummary { get; set; }

    public string? ReviewIssues { get; set; }

    public DateTime? ReviewedAt { get; set; }

}
