using System;

namespace AgenticDev.API.Interfaces;

public interface IProjectFilesService
{
    Task<string[]> GetFilesAsync(
        string projectPath,
        CancellationToken cancellationToken = default);

    Task<string?> ReadFileAsync(
        string projectPath,
        string relativePath,
        CancellationToken cancellationToken = default);

    Task WriteFileAsync(string projectPath, string relativePath, string content, CancellationToken cancellationToken = default);
    Task CreateFileAsync(string projectPath, string relativePath, string content, CancellationToken cancellationToken = default);
    Task<bool> DeleteFileAsync(string projectPath, string relativePath, CancellationToken cancellationToken = default);
}
