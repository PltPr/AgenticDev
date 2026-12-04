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
}
