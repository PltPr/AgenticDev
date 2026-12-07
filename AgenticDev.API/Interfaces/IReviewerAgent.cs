
namespace AgenticDev.API.Interfaces;

public interface IReviewerAgent
{
    Task<ReviewerAgentResult> ReviewAsync(
        string projectPath,
        string taskDescription,
        string approvedPlan,
        string developerSummary,
        IReadOnlyList<string> developerChanges,
        CancellationToken cancellationToken = default);
}

public record ReviewerAgentResult(
    bool ReviewApproved,
    bool IsBuildSuccess,
    string Summary,
    IReadOnlyList<string> Issues);
