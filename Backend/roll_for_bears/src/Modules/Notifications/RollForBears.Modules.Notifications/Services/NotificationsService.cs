using Microsoft.EntityFrameworkCore;
using RollForBears.Modules.Notifications.Contracts.Api;
using RollForBears.Modules.Notifications.Contracts.DTOs;
using RollForBears.Modules.Notifications.Database;
using RollForBears.Modules.Shared_Kernel.Exceptions;

namespace RollForBears.Modules.Notifications.Services;

public class NotificationsService  : INotificationApi
{
    private readonly NotificationsDbContext _dbContext;

    public NotificationsService(NotificationsDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<ICollection<NotificationDto>> GetUserNotificationsAsync(Guid userUuid, int page, int pageSize,
        CancellationToken cancellationToken)
    {
        var notifications = await _dbContext.Notifications
            .Where(n => n.OwnerUuid == userUuid)
            .OrderBy(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(n => new NotificationDto
            {
                Uuid = n.Uuid,
                CreatedAt = n.CreatedAt,
                Message = n.Message,
                OwnerUuid = n.OwnerUuid,
                TargetUuid = n.TargetUuid,
                Type = n.Type
            }).ToListAsync(cancellationToken);
        return notifications;
    }
    
    public async Task RemoveUserNotificationAsync(Guid notificationId, Guid userUuid, CancellationToken cancellationToken)
    {
        var notification = await _dbContext.Notifications
            .FirstOrDefaultAsync(n => n.OwnerUuid == userUuid && n.Uuid == notificationId, cancellationToken);

        if (notification == null)
        {
            throw new NotFoundException("Notification not found");
        }
        _dbContext.Notifications.Remove(notification);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}