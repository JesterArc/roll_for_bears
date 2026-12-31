using RollForBears.Modules.Shared_Kernel.Events;

namespace RollForBears.Modules.Shared_Kernel;

public interface IEventBus
{
    Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : class, IEvent;
}