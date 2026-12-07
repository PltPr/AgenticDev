
using AgenticDev.API.Interfaces;
using System;
using System.Text;

namespace AgenticDev.API.Services;

public class ProjectFilesService : IProjectFilesService
{
    private static readonly HashSet<string> ExcludedDirectories =
    [
        "bin",
        "obj",
        ".git",
        ".vs",
        "node_modules",
        ".idea"
    ];

    private static readonly HashSet<string> ExcludedExtensions =
    [
        ".dll",
        ".pdb",
        ".cache",
        ".exe",
        ".tmp"
    ];

    private static readonly UTF8Encoding Utf8NoBom = new(false);

    public async Task CreateFileAsync(string projectPath, string relativePath, string content, CancellationToken cancellationToken = default)
    {
        var fullFilePath = ResolveSafePath(projectPath, relativePath);

        if (File.Exists(fullFilePath))
            throw new IOException(
                $"File '{relativePath}' already exists. Use WriteFileAsync to modify it.");

        var directory = Path.GetDirectoryName(fullFilePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        await File.WriteAllTextAsync(
            fullFilePath,
            content,
            Utf8NoBom,
            cancellationToken);
    }

    public Task<bool> DeleteFileAsync(string projectPath, string relativePath, CancellationToken cancellationToken = default)
    {
        var fullFilePath = ResolveSafePath(projectPath, relativePath);

        if (!File.Exists(fullFilePath))
            return Task.FromResult(false);

        File.Delete(fullFilePath);
        return Task.FromResult(true);
    }

    public Task<string[]> GetFilesAsync(
        string projectPath,
        CancellationToken cancellationToken = default)
    {
        ValidateProjectPath(projectPath);

        var files = Directory
            .EnumerateFiles(projectPath, "*", SearchOption.AllDirectories)
            .Where(file =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var relativePath = Path.GetRelativePath(projectPath, file);
                var parts = relativePath.Split(
                    Path.DirectorySeparatorChar,
                    Path.AltDirectorySeparatorChar);

                // Pomijamy pliki znajdujące się w katalogach technicznych.
                if (parts.Any(part => ExcludedDirectories.Contains(part)))
                    return false;

                // Pomijamy pliki binarne i tymczasowe.
                var extension = Path.GetExtension(file);

                return !ExcludedExtensions.Contains(extension);
            })
            .Select(file => Path.GetRelativePath(projectPath, file))
            .ToArray();

        return Task.FromResult(files);
    }

    public async Task<string?> ReadFileAsync(
    string projectPath,
    string relativePath,
    CancellationToken cancellationToken = default)
    {
        var fullFilePath = ResolveSafePath(projectPath, relativePath);

        if (!File.Exists(fullFilePath))
            return null;

        return await File.ReadAllTextAsync(
            fullFilePath,
            cancellationToken);
    }

    public async Task WriteFileAsync(string projectPath, string relativePath, string content, CancellationToken cancellationToken = default)
    {
        var fullFilePath = ResolveSafePath(projectPath, relativePath);

        if (!File.Exists(fullFilePath))
            throw new FileNotFoundException(
                $"File '{relativePath}' does not exist. Use CreateFileAsync for new files.");

        await File.WriteAllTextAsync(
            fullFilePath,
            content,
            Utf8NoBom,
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

    private string ResolveSafePath(string projectPath, string relativePath)
    {
        ValidateProjectPath(projectPath);

        if (string.IsNullOrWhiteSpace(relativePath))
            throw new ArgumentException("Relative path is empty.");

        var fullProjectPath = Path.GetFullPath(projectPath);
        var fullFilePath = Path.GetFullPath(
            Path.Combine(fullProjectPath, relativePath));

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

        var parts = Path.GetRelativePath(fullProjectPath, fullFilePath).Split(
            Path.DirectorySeparatorChar,
            Path.AltDirectorySeparatorChar);

        if (parts.Any(part => ExcludedDirectories.Contains(part)))
        {
            throw new UnauthorizedAccessException(
                "Access to technical directories (bin, obj, .git, ...) is forbidden.");
        }

        return fullFilePath;
    }
}
