using RollForBears.Modules.Notifications.Contracts.Api;
using RollForBears.Modules.Shared_Kernel;
using RollForBears.Modules.Shared_Kernel.Events;

namespace RollForBears.Modules.Notifications.Services;

public class NotificationService  : INotificationApi
{
    private readonly IEventBus _eventBus;

    public NotificationService(IEventBus eventBus)
    {
        _eventBus = eventBus;
    }
    public async Task Test()
    {
        await _eventBus.PublishAsync(new UserRegistered(Guid.NewGuid(), Guid.Empty));
    }
}