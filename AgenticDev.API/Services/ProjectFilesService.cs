using System;
using AgenticDev.API.Interfaces;

namespace AgenticDev.API.Services;

public class ProjectFilesService : IProjectFilesService
{
    public Task<string[]> GetFilesAsync(string projectPath, CancellationToken cancellationToken = default)
    {
        ValidateProjectPath(projectPath);

        var files = Directory.GetFiles(projectPath,"*",SearchOption.AllDirectories)
            .Select(f => Path.GetRelativePath(projectPath, f))
            .ToArray();

        return Task.FromResult(files);
    }

    public async Task<string?> ReadFileAsync(string projectPath, string relativePath, CancellationToken cancellationToken = default)
    {
        ValidateProjectPath(projectPath);

        var fullProjectPath = Path.GetFullPath(projectPath);
        var fullFilePath = Path.GetFullPath(Path.Combine(fullProjectPath, relativePath));

        var prefix = fullProjectPath.TrimEnd(
            Path.DirectorySeparatorChar,
            Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;

        if (!fullFilePath.StartsWith(
                prefix,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException(
                "Access outside the project directory is forbidden.");
        }

        if (!File.Exists(fullFilePath))
            return null;

        return await File.ReadAllTextAsync(
            fullFilePath,
            cancellationToken);
    }

    private void ValidateProjectPath(string projectPath)
    {
        if (string.IsNullOrWhiteSpace(projectPath))
            throw new ArgumentException("Project path is empty.");

        var fullPath = Path.GetFullPath(projectPath);

        if (!Directory.Exists(fullPath))
            throw new DirectoryNotFoundException(
                "Project directory does not exist.");
    }
}
