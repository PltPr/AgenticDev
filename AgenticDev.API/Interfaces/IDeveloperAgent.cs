namespace AgenticDev.API.Interfaces
{
    public interface IDeveloperAgent
    {
        Task<DeveloperAgentResult> ExecuteAsync(
        string projectPath,
        string taskDescription,
        string approvedPlan,
        CancellationToken cancellationToken = default);
    }
        public record DeveloperAgentResult(
        string Summary,
        IReadOnlyList<string> Changes);
}
