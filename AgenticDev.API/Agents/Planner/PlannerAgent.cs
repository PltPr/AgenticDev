using AgenticDev.API.Interfaces;
using AgenticDevTeam.Api.Models;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace AgenticDev.API.Agents.Planner;

public class PlannerAgent : IPlannerAgent
{
    private readonly IModelClientFactory _modelClientFactory;
    private readonly IProjectFilesService _fileService;
    private readonly ILogger<PlannerAgent> _logger;
    private readonly ILoggerFactory _loggerFactory;

    public PlannerAgent(
        IModelClientFactory modelClientFactory,
        IProjectFilesService fileService,
        ILogger<PlannerAgent> logger,
        ILoggerFactory loggerFactory)
    {
        _modelClientFactory = modelClientFactory;
        _fileService = fileService;
        _logger = logger;
        _loggerFactory = loggerFactory;
    }

    public async Task<string> CreatePlanAsync(
        AiTask task,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[PLANNER] Starting analysis for task {TaskId}. Project: {ProjectPath}",
            task.Id,
            task.ProjectPath);

        var chatClient = _modelClientFactory.Create("mistral-small3.2:24b");

        var tools = new PlannerTools(
            _fileService,
            _loggerFactory.CreateLogger<PlannerTools>(),
            task.ProjectPath);

        var getFilesTool = AIFunctionFactory.Create(
            tools.GetProjectFilesAsync,
            name: "get_project_files");

        var readFileTool = AIFunctionFactory.Create(
            tools.ReadProjectFileAsync,
            name: "read_project_file");

        _logger.LogInformation(
            "[PLANNER] GetProjectFiles schema: {Schema}",
            getFilesTool.JsonSchema.GetRawText());

        _logger.LogInformation(
            "[PLANNER] ReadProjectFile schema: {Schema}",
            readFileTool.JsonSchema.GetRawText());

        AIAgent agent = chatClient.AsAIAgent(
            name: "Planner",
            instructions: PlannerInstruction.SystemPrompt,
            tools:
            [
                getFilesTool,
                readFileTool
            ]
        );

        var prompt = $"""
            Przygotuj plan realizacji zadania.

            Opis zadania:
            {task.Description}

            Ścieżka projektu:
            {task.ProjectPath}

            Najpierw przeanalizuj strukturę projektu za pomocą dostępnych narzędzi.
            Następnie przeczytaj pliki istotne dla zadania.
            Na podstawie analizy przygotuj konkretny plan implementacji.
            """;

        var response = await agent.RunAsync(
            prompt,
            cancellationToken: cancellationToken);

        _logger.LogInformation(
            "[PLANNER] Analysis finished for task {TaskId}",
            task.Id);

        return response.ToString();
    }
}
