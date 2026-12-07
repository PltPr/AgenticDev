using System.ComponentModel;
using AgenticDev.API.Interfaces;

namespace AgenticDev.API.Agents.Planner;

public class PlannerTools
{
    private readonly IProjectFilesService _fileService;
    private readonly ILogger<PlannerTools> _logger;
    private readonly string _projectPath;

    public PlannerTools(
        IProjectFilesService fileService,
        ILogger<PlannerTools> logger,
        string projectPath)
    {
        _fileService = fileService;
        _logger = logger;
        _projectPath = projectPath;
    }

    [Description(
        "Returns the complete list of files in the user's project as relative paths. " +
        "Takes no arguments. Call this FIRST, before anything else. " +
        "The returned paths are the ONLY valid values for the 'relativePath' argument of read_project_file.")]
    public async Task<string[]> GetProjectFilesAsync(
        CancellationToken cancellationToken = default)
    {
        var files = await _fileService.GetFilesAsync(_projectPath, cancellationToken);

        _logger.LogInformation("[PLANNER TOOL] GetProjectFiles returned {Count} files", files.Length);

        return files;
    }

    [Description(
        "Reads and returns the full text content of ONE file from the user's project. " +
        "Call it once per file. Use it for every source file you need to understand (.cs, .json, .csproj). " +
        "If the file does not exist, an error message is returned.")]
    public async Task<string> ReadProjectFileAsync(
        [Description(
            "Relative path of the file, copied EXACTLY as returned by get_project_files, " +
            "e.g. 'Controllers/TaskController.cs'. Never an absolute path, never a guessed path.")]
        string relativePath,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("[PLANNER TOOL] ReadProjectFile called. File: {File}", relativePath);

        var content = await _fileService.ReadFileAsync(
            _projectPath, relativePath, cancellationToken);

        _logger.LogInformation(
            "[PLANNER TOOL] ReadProjectFile returned {Length} characters. File: {File}",
            content?.Length ?? 0, relativePath);

        if (content is null)
        {
            return $"ERROR: File '{relativePath}' not found. " +
                   "Call get_project_files and use a path exactly as listed there.";
        }

        return $"=== FILE: {relativePath} ===\n{content}\n=== END OF FILE ===";
    }
}