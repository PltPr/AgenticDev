
using System.Threading.Channels;
using AgenticDev.API.Interfaces;
using AgenticDevTeam.Api.Models;

namespace AgenticDev.API.Services.Queue;

public class AiTaskQueue : IAiTaskQueue
{
    private readonly Channel<AiTask> _queue;

    public AiTaskQueue()
    {
        var options = new BoundedChannelOptions(100)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false
        };

        _queue = Channel.CreateBounded<AiTask>(options);
    }

    public async ValueTask EnqueueAsync(
        AiTask task,
        CancellationToken cancellationToken = default)
    {
        await _queue.Writer.WriteAsync(task, cancellationToken);
    }

    public async ValueTask<AiTask> DequeueAsync(
        CancellationToken cancellationToken)
    {
        return await _queue.Reader.ReadAsync(cancellationToken);
    }
}
