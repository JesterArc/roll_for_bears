using Microsoft.AspNetCore.Mvc;
using RollForBears.Modules.Notifications.Contracts.Api;

namespace RollForBears.Modules.Notifications.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class NotificationController : ControllerBase
{
    private readonly INotificationApi _notificationApi;

    public NotificationController(INotificationApi notificationApi)
    {
        _notificationApi = notificationApi;
    }
    
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        await _notificationApi.Test();
        return Ok();
    }
}