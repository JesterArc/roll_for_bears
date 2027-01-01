using RollForBears.Modules.Notifications.Contracts.DTOs;

namespace RollForBears.Modules.Notifications.Contracts.Api;

public interface INotificationApi
{
    public Task<ICollection<NotificationDto>> GetUserNotificationsAsync(Guid userUuid, int page, int pageSize,
        CancellationToken cancellationToken);
    public Task RemoveUserNotificationAsync(Guid notificationId, Guid userUuid, CancellationToken cancellationToken);
}