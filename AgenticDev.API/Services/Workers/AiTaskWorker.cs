
using AgenticDev.API.Interfaces;
using AgenticDev.API.Services.Queue;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AgenticDev.API.Services.Workers;

public class AiTaskWorker : BackgroundService
{
    private readonly IAiTaskQueue _taskQueue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AiTaskWorker> _logger;

    public AiTaskWorker(
        IAiTaskQueue taskQueue,
        IServiceScopeFactory scopeFactory,
        ILogger<AiTaskWorker> logger)
    {
        _taskQueue = taskQueue;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation("AI Task Worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var task = await _taskQueue.DequeueAsync(stoppingToken);

                _logger.LogInformation(
                    "Received AI task {TaskId}: {Description}",
                    task.Id,
                    task.Description);

                using var scope = _scopeFactory.CreateScope();

                var orchestrator = scope.ServiceProvider.GetRequiredService<IAgentOrchestrator>();

                await orchestrator.ProcessTaskAsync(task, stoppingToken);

                // Tutaj później pobierzemy IAgentOrchestrator
                // i przekażemy mu odebrane zadanie.
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "An error occurred while processing an AI task.");
            }
        }

        _logger.LogInformation("AI Task Worker stopped.");
    }
}
