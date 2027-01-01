using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using RollForBears.Modules.Notifications.Contracts.Api;
using RollForBears.Modules.Shared_Kernel.Exceptions;

namespace RollForBears.Modules.Notifications.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationApi _notificationApi;

    public NotificationsController(INotificationApi notificationApi)
    {
        _notificationApi = notificationApi;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetUserNotificationsAsync(CancellationToken cancellationToken,
        [FromQuery] int page=1, [FromQuery] int pageSize=10)
    {
        var userUuid = GetUuidIfLoggedIn();
        var notifications = await _notificationApi.GetUserNotificationsAsync(userUuid, page, 
            pageSize, cancellationToken);
        return Ok(notifications);
    }

    [HttpDelete("{notificationUuid:guid}")]
    public async Task<IActionResult> DeleteNotificationAsync([FromRoute] Guid notificationUuid,
        CancellationToken cancellationToken)
    {
        var userUuid = GetUuidIfLoggedIn();
        await _notificationApi.RemoveUserNotificationAsync(notificationUuid, userUuid, cancellationToken);
        return NoContent();
    }
    
    private Guid GetUuidIfLoggedIn()
    {
        var uuid = Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? Guid.Empty.ToString());
        if (uuid == Guid.Empty)
        {
            throw new UnauthorizedAccessCustomException("You are not logged in");
        }
        return uuid;
    }
}