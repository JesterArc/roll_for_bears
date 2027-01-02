using MediatR;
using RollForBears.Modules.Notifications.Database;
using RollForBears.Modules.Notifications.Models;
using RollForBears.Modules.Shared_Kernel.Events;
using RollForBears.Modules.Users.Contracts.Api;

namespace RollForBears.Modules.Notifications.Services;

public class FriendRequestSentHandler : INotificationHandler<FriendRequestSent>
{
    private readonly NotificationsDbContext _dbContext;
    private readonly IUsersApi _usersApi;

    public FriendRequestSentHandler(NotificationsDbContext dbContext, IUsersApi usersApi)
    {
        _dbContext = dbContext;
        _usersApi = usersApi;
    }
    
    public async Task Handle(FriendRequestSent notification, CancellationToken cancellationToken)
    {
        var username = await _usersApi.GetPlayerUsernameAsync(notification.UserUuid, cancellationToken);
        if (string.IsNullOrWhiteSpace(username)) return;
        var message = $"{username} has sent you a friend request.";

        var newNotification = new Notification
        {
            Uuid = Guid.NewGuid(),
            Message = message,
            TargetUuid = notification.UserUuid,
            Type = notification.GetType().Name,
            OwnerUuid = notification.FriendUuid,
            CreatedAt = notification.TimeStamp
        };
        
        _dbContext.Notifications.Add(newNotification);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}