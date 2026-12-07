using AgenticDev.API.Interfaces;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using System.Text.Json;

namespace AgenticDev.API.Agents.Reviewer
{
    public class ReviewerAgent : IReviewerAgent
    {
        private readonly IModelClientFactory _modelClientFactory;
        private readonly IProjectFilesService _fileService;
        private readonly ILoggerFactory _loggerFactory;
        private readonly ILogger<ReviewerAgent> _logger;

        public ReviewerAgent(
            IModelClientFactory modelClientFactory,
            IProjectFilesService fileService,
            ILoggerFactory loggerFactory)
        {
            _modelClientFactory = modelClientFactory;
            _fileService = fileService;
            _loggerFactory = loggerFactory;
            _logger = loggerFactory.CreateLogger<ReviewerAgent>();
        }

        public async Task<ReviewerAgentResult> ReviewAsync(string projectPath, string taskDescription, string approvedPlan, string developerSummary, IReadOnlyList<string> developerChanges, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(
            "Starting ReviewerAgent for project: {ProjectPath}",
            projectPath);

            var chatClient = _modelClientFactory.Create("gpt-oss:20b");

            var tools = new ReviewerTools(
            _fileService,
            _loggerFactory.CreateLogger<ReviewerTools>(),
            projectPath);

            AIAgent agent = chatClient.AsAIAgent(
                name: "Reviewer",
                instructions: ReviewerInstruction.SystemPrompt,
                tools:
                [
                    AIFunctionFactory.Create(tools.GetProjectFilesAsync),
                AIFunctionFactory.Create(tools.ReadProjectFileAsync),
                AIFunctionFactory.Create(tools.RunBuildAsync)
                ]);

            var changes = string.Join(
            Environment.NewLine,
            developerChanges.Select(change => $"- {change}"));

            var prompt = $"""
            ORIGINAL TASK:
            {taskDescription}

            IMPLEMENTATION PLAN:
            {approvedPlan}

            DEVELOPER REPORT (includes the section "Faktyczne zmiany w plikach"):
            {changes}

            Start by calling get_project_files.
            Read every file changed by the Developer.
            Read relevant dependencies.
            Then call run_build exactly once.
            Only after that, write the review.
            """;

            var response = await agent.RunAsync(
                prompt,
                cancellationToken: cancellationToken);

            bool reviewApproved = false;
            string summary;

            try
            {
                var json = response.Text.Trim();

                if (json.StartsWith("```"))
                {
                    json = json
                        .Replace("```json", "")
                        .Replace("```", "")
                        .Trim();
                }

                var assessment = JsonSerializer.Deserialize<ReviewerAssessment>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (assessment is null)
                    throw new JsonException("Empty Reviewer response.");

                reviewApproved = assessment.ReviewApproved;
                summary = assessment.Summary;
            }
            catch (JsonException ex)
            {
                _logger.LogError(
                    ex,
                    "Could not parse Reviewer response for project {ProjectPath}",
                    projectPath);

                summary = "Reviewer returned an invalid response format.";
            }

            var isBuildSuccess = tools.IsBuildSuccess ?? false;

            _logger.LogInformation(
            "ReviewerAgent finished reviewing project: {ProjectPath}",
            projectPath);

            return new ReviewerAgentResult(
            reviewApproved,
            isBuildSuccess,
            summary,
            tools.BuildIssues);
        }
        private sealed record ReviewerAssessment(
        bool ReviewApproved,
        string Summary);
    }
}
