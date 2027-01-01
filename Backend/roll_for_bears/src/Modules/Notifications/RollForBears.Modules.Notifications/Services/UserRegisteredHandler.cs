using MediatR;
using RollForBears.Modules.Notifications.Database;
using RollForBears.Modules.Notifications.Models;
using RollForBears.Modules.Shared_Kernel.Events;
using RollForBears.Modules.Users.Contracts.Api;

namespace RollForBears.Modules.Notifications.Services;

public class UserRegisteredHandler : INotificationHandler<UserRegistered>
{
    private readonly NotificationsDbContext _dbContext;
    private readonly IUsersApi _usersApi;

    public UserRegisteredHandler(NotificationsDbContext dbContext, IUsersApi usersApi)
    {
        _dbContext = dbContext;
        _usersApi = usersApi;
    }
    
    public async Task Handle(UserRegistered @event, CancellationToken cancellationToken)
    {
        var username = await _usersApi.GetPlayerUsernameAsync(@event.UserUuid, cancellationToken);
        if (string.IsNullOrWhiteSpace(username)) return;
        var message = $"Welcome to Roll for Bears {username}! We are so happy to have you here - " +
                      "take a seat and make yourself comfortable";

        var notification = new Notification
        {
            Uuid = Guid.NewGuid(),
            Message = message,
            TargetUuid = @event.UserUuid,
            Type = @event.GetType().Name,
            OwnerUuid = @event.UserUuid,
            CreatedAt = @event.TimeStamp
        };
        
        _dbContext.Notifications.Add(notification);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}