using System.ComponentModel;
using AgenticDev.API.Interfaces;

namespace AgenticDev.API.Agents.Developer;

public class DeveloperTools
{
    private readonly IProjectFilesService _fileService;
    private readonly ILogger<DeveloperTools> _logger;
    private readonly string _projectPath;
    private readonly List<string> _changes = new();
    public IReadOnlyList<string> Changes => _changes;

    public DeveloperTools(
        IProjectFilesService fileService,
        ILogger<DeveloperTools> logger,
        string projectPath)
    {
        _fileService = fileService;
        _logger = logger;
        _projectPath = projectPath;
    }

    [Description(
        "Returns the complete list of files in the user's project as relative paths. " +
        "Takes no arguments. Call this FIRST, before anything else. " +
        "The returned paths are the ONLY valid values for the 'relativePath' argument " +
        "of read_project_file, write_project_file and delete_project_file.")]
    public async Task<string[]> GetProjectFilesAsync(
        CancellationToken cancellationToken = default)
    {
        var files = await _fileService.GetFilesAsync(_projectPath, cancellationToken);

        _logger.LogInformation("[DEVELOPER TOOL] GetProjectFiles returned {Count} files", files.Length);

        return files;
    }

    [Description(
        "Reads and returns the full text content of ONE existing file from the user's project. " +
        "Call it once per file. You MUST read a file with this tool before you modify it " +
        "with write_project_file. If the file does not exist, an error message is returned.")]
    public async Task<string> ReadProjectFileAsync(
        [Description(
            "Relative path of the file, copied EXACTLY as returned by get_project_files, " +
            "e.g. 'Controllers/TaskController.cs'. Never an absolute path, never a guessed path.")]
        string relativePath,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("[DEVELOPER TOOL] ReadProjectFile called. File: {File}", relativePath);

        var content = await _fileService.ReadFileAsync(
            _projectPath, relativePath, cancellationToken);

        _logger.LogInformation(
            "[DEVELOPER TOOL] ReadProjectFile returned {Length} characters. File: {File}",
            content?.Length ?? 0, relativePath);

        if (content is null)
        {
            return $"ERROR: File '{relativePath}' not found. " +
                   "Call get_project_files and use a path exactly as listed there. " +
                   "If this is a NEW file, use create_project_file.";
        }

        return $"=== FILE: {relativePath} ===\n{content}\n=== END OF FILE ===";
    }

    [Description(
        "MODIFIES an EXISTING file by REPLACING its entire content with the 'content' argument. " +
        "'content' must be the COMPLETE new file from the first line to the last: all usings, " +
        "namespace, every class and every method, including the parts you did not change. " +
        "Never use placeholders such as '// ...' or '// rest of the code', the file would be destroyed. " +
        "Do not wrap the content in markdown code fences. " +
        "The file must already exist and should have been read with read_project_file first. " +
        "To make a NEW file use create_project_file.")]
    public async Task<string> WriteProjectFileAsync(
        [Description(
            "Relative path of an EXISTING file, copied EXACTLY as returned by get_project_files.")]
        string relativePath,
        [Description(
            "The COMPLETE new content of the file. Raw source code only, no markdown fences.")]
        string content,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("[DEVELOPER TOOL] WriteProjectFile called. File: {File}", relativePath);

        var existing = await _fileService.ReadFileAsync(
            _projectPath, relativePath, cancellationToken);

        if (existing is null)
        {
            return $"ERROR: File '{relativePath}' does not exist. " +
                   "Use a path exactly as listed by get_project_files, " +
                   "or use create_project_file for a NEW file.";
        }

        await _fileService.WriteFileAsync(
            _projectPath, relativePath, content, cancellationToken);

        _changes.Add($"MODIFIED: {relativePath}");

        _logger.LogInformation(
            "[DEVELOPER TOOL] WriteProjectFile OK. File: {File}, {Length} characters",
            relativePath, content.Length);

        return $"OK: File '{relativePath}' was updated. Continue with the next step of the plan.";
    }

    [Description(
        "Creates a NEW file with the given content. Fails if the file already exists " +
        "(then use read_project_file and write_project_file instead). " +
        "'content' must be the COMPLETE file: usings, namespace, class. " +
        "Raw source code only, no markdown fences. Missing folders are created automatically. " +
        "Put the file in the folder that matches the project's existing structure " +
        "and use the namespace that matches that folder.")]
    public async Task<string> CreateProjectFileAsync(
        [Description(
            "Relative path of the NEW file, e.g. 'Services/NewService.cs'. " +
            "Never absolute, must not contain '..'.")]
        string relativePath,
        [Description(
            "The COMPLETE content of the new file. Raw source code only, no markdown fences.")]
        string content,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("[DEVELOPER TOOL] CreateProjectFile called. File: {File}", relativePath);

        var existing = await _fileService.ReadFileAsync(
            _projectPath, relativePath, cancellationToken);

        if (existing is not null)
        {
            return $"ERROR: File '{relativePath}' already exists. " +
                   "Use read_project_file and then write_project_file to modify it.";
        }

        await _fileService.CreateFileAsync(
            _projectPath, relativePath, content, cancellationToken);

        _changes.Add($"CREATED: {relativePath}");

        _logger.LogInformation(
            "[DEVELOPER TOOL] CreateProjectFile OK. File: {File}, {Length} characters",
            relativePath, content.Length);

        return $"OK: File '{relativePath}' was created. Continue with the next step of the plan.";
    }

    [Description(
        "DELETES an existing file permanently. Use it ONLY when the plan explicitly says " +
        "that a file must be deleted. The path must match a file from get_project_files exactly.")]
    public async Task<string> DeleteProjectFileAsync(
        [Description(
            "Relative path of the file to delete, copied EXACTLY as returned by get_project_files.")]
        string relativePath,
        CancellationToken cancellationToken = default)
    {
        _logger.LogWarning("[DEVELOPER TOOL] DeleteProjectFile called. File: {File}", relativePath);

        var deleted = await _fileService.DeleteFileAsync(
            _projectPath, relativePath, cancellationToken);

        if (!deleted)
        {
            return $"ERROR: File '{relativePath}' does not exist. Nothing was deleted. " +
                   "Use a path exactly as listed by get_project_files.";
        }

        _changes.Add($"DELETED: {relativePath}");

        _logger.LogWarning("[DEVELOPER TOOL] DeleteProjectFile OK. File: {File}", relativePath);

        return $"OK: File '{relativePath}' was deleted. Continue with the next step of the plan.";
    }
}