using AgenticDev.API.Interfaces;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace AgenticDev.API.Agents.Developer
{
    public class DeveloperAgent : IDeveloperAgent
    {
        private readonly IModelClientFactory _modelClientFactory;
        private readonly IProjectFilesService _fileService;
        private readonly ILoggerFactory _loggerFactory;
        private readonly ILogger<DeveloperAgent> _logger;
        public DeveloperAgent(IModelClientFactory modelClientFactory, IProjectFilesService fileService, ILoggerFactory loggerFactory)
        {
            _modelClientFactory = modelClientFactory;
            _fileService = fileService;
            _loggerFactory = loggerFactory;
            _logger = loggerFactory.CreateLogger<DeveloperAgent>();
        }
        public async Task<DeveloperAgentResult> ExecuteAsync(string projectPath, string taskDescription, string approvedPlan, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(
            "Starting DeveloperAgent for project: {ProjectPath}",
            projectPath);

            var chatClient = _modelClientFactory.Create("devstral-small-2:24b");

            var tools = new DeveloperTools(
            _fileService,
            _loggerFactory.CreateLogger<DeveloperTools>(),
            projectPath);

            AIAgent agent = chatClient.AsAIAgent(
                name: "Developer",
                instructions: DeveloperInstruction.SystemPrompt,
                tools:
                [
                    AIFunctionFactory.Create(tools.GetProjectFilesAsync),
                    AIFunctionFactory.Create(tools.ReadProjectFileAsync),
                    AIFunctionFactory.Create(tools.WriteProjectFileAsync),
                    AIFunctionFactory.Create(tools.CreateProjectFileAsync),
                    AIFunctionFactory.Create(tools.DeleteProjectFileAsync)
                ]);

            var prompt = $"""
            ORIGINAL TASK:
            {taskDescription}

            APPROVED IMPLEMENTATION PLAN (implement exactly this):
            {approvedPlan}

            Start by calling get_project_files. Then go through the plan file by file, in the given order:
            read each existing file, then write the complete updated file with the tools.
            When every file from the plan is done, write the final report.
            """;

            var response = await agent.RunAsync(
            prompt,
            cancellationToken: cancellationToken);

            var changes = tools.Changes.ToArray();

            _logger.LogInformation(
            "DeveloperAgent finished. Changes count: {ChangesCount}",
            changes.Length);

            return new DeveloperAgentResult(
                response.Text,
                changes);
        }
    }
}
