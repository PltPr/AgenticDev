
using System.ComponentModel;
using System.Diagnostics;
using AgenticDev.API.Interfaces;

namespace AgenticDev.API.Agents.Reviewer;

public class ReviewerTools
{
    private readonly IProjectFilesService _fileService;
    private readonly ILogger<ReviewerTools> _logger;
    private readonly string _projectPath;

    public bool? IsBuildSuccess { get; private set; }

    public List<string> BuildIssues { get; } = [];

    public ReviewerTools(
        IProjectFilesService fileService,
        ILogger<ReviewerTools> logger,
        string projectPath)
    {
        _fileService = fileService;
        _logger = logger;
        _projectPath = projectPath;
    }

    [Description(
        "Returns the complete list of files in the user's project as relative paths. " +
        "Takes no arguments. Call this FIRST, before anything else.")]
    public async Task<string[]> GetProjectFilesAsync(
        CancellationToken cancellationToken = default)
    {
        var files = await _fileService.GetFilesAsync(
            _projectPath,
            cancellationToken);

        _logger.LogInformation(
            "[REVIEWER TOOL] GetProjectFiles returned {Count} files",
            files.Length);

        return files;
    }

    [Description(
        "Reads the full text content of ONE file from the user's project. " +
        "Use it for every file changed by the Developer and relevant dependencies.")]
    public async Task<string> ReadProjectFileAsync(
        [Description(
            "Relative path of the file, copied exactly as returned by get_project_files.")]
        string relativePath,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[REVIEWER TOOL] ReadProjectFile called. File: {File}",
            relativePath);

        var content = await _fileService.ReadFileAsync(
            _projectPath,
            relativePath,
            cancellationToken);

        _logger.LogInformation(
            "[REVIEWER TOOL] ReadProjectFile returned {Length} characters. File: {File}",
            content?.Length ?? 0,
            relativePath);

        if (content is null)
        {
            return $"ERROR: File '{relativePath}' not found. " +
                   "Call get_project_files and use a path exactly as listed there.";
        }

        return $"=== FILE: {relativePath} ===\n{content}\n=== END OF FILE ===";
    }

    [Description(
        "Builds the project using 'dotnet build'. " +
        "Returns BUILD SUCCEEDED or BUILD FAILED with relevant errors. " +
        "Call this exactly once, after reading the changed files.")]
    public async Task<string> RunBuildAsync(
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("[REVIEWER TOOL] RunBuild called");

        // Reset previous results.
        IsBuildSuccess = null;
        BuildIssues.Clear();

        var psi = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = "build --nologo",
            WorkingDirectory = _projectPath,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        try
        {
            using var process = new Process
            {
                StartInfo = psi
            };

            if (!process.Start())
            {
                IsBuildSuccess = false;
                BuildIssues.Add("Could not start the dotnet process.");

                return "BUILD FAILED: Could not start the dotnet process.";
            }

            var outputTask = process.StandardOutput.ReadToEndAsync(
                cancellationToken);

            var errorTask = process.StandardError.ReadToEndAsync(
                cancellationToken);

            try
            {
                await process.WaitForExitAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                }

                throw;
            }

            var output = await outputTask;
            var error = await errorTask;

            var fullOutput = output + Environment.NewLine + error;

            if (process.ExitCode == 0)
            {
                IsBuildSuccess = true;

                _logger.LogInformation(
                    "[REVIEWER TOOL] Build succeeded");

                return "BUILD SUCCEEDED. The project compiles successfully.";
            }

            IsBuildSuccess = false;

            var errors = fullOutput
                .Split('\n')
                .Where(line =>
                    line.Contains(
                        ": error ",
                        StringComparison.OrdinalIgnoreCase) ||
                    line.Contains(
                        "error NU",
                        StringComparison.OrdinalIgnoreCase))
                .Select(line => line.Trim())
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Distinct()
                .Take(30)
                .ToArray();

            if (errors.Length > 0)
            {
                BuildIssues.AddRange(errors);
            }
            else
            {
                BuildIssues.Add(
                    TruncateOutput(fullOutput));
            }

            _logger.LogWarning(
                "[REVIEWER TOOL] Build failed. Exit code: {ExitCode}. Errors: {Count}",
                process.ExitCode,
                BuildIssues.Count);

            return
                $"BUILD FAILED. Exit code: {process.ExitCode}.\n" +
                $"Errors:\n{string.Join(Environment.NewLine, BuildIssues)}";
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning(
                "[REVIEWER TOOL] Build was cancelled");

            throw;
        }
        catch (Exception ex)
        {
            IsBuildSuccess = false;

            BuildIssues.Clear();
            BuildIssues.Add(
                $"Could not execute dotnet build: {ex.Message}");

            _logger.LogError(
                ex,
                "[REVIEWER TOOL] Failed to execute dotnet build");

            return
                $"BUILD FAILED: Could not execute dotnet build. " +
                $"Details: {ex.Message}";
        }
    }

    private static string TruncateOutput(string output)
    {
        const int maxLength = 6000;

        return output.Length <= maxLength
            ? output
            : output[..maxLength] + "\n... output truncated.";
    }
}
