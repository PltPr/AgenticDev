
using System.Threading.Channels;
using AgenticDev.API.Interfaces;
using AgenticDevTeam.Api.Models;

namespace AgenticDev.API.Services.Queue;

public class AiTaskQueue : IAiTaskQueue
{
    private readonly Channel<Guid> _queue;

    public AiTaskQueue()
    {
        var options = new BoundedChannelOptions(100)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false
        };

        _queue = Channel.CreateBounded<Guid>(options);
    }

    public async ValueTask EnqueueAsync(
        Guid taskId,
        CancellationToken cancellationToken = default)
    {
        await _queue.Writer.WriteAsync(taskId, cancellationToken);
    }

    public async ValueTask<Guid> DequeueAsync(
        CancellationToken cancellationToken)
    {
        return await _queue.Reader.ReadAsync(cancellationToken);
    }
}
