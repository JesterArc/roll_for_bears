using RollForBears.Modules.Shared_Kernel;
using RollForBears.Modules.Shared_Kernel.Events;

namespace RollForBears.Api;

internal sealed class EventBus(InMemoryMessageQueue queue) : IEventBus
{
    public async Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : class, IEvent
    {
        await queue.Writer.WriteAsync(@event, cancellationToken);
    }
}