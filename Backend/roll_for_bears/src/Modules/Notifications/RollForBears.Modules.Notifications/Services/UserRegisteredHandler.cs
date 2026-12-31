using MediatR;
using RollForBears.Modules.Shared_Kernel.Events;

namespace RollForBears.Modules.Notifications.Services;

public class UserRegisteredHandler : INotificationHandler<UserRegistered>
{
    public async Task Handle(UserRegistered notification, CancellationToken cancellationToken)
    {
        await Task.Delay(5000, cancellationToken);
        Console.WriteLine(notification.ToString());
    }
}