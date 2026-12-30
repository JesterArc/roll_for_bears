using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using RollForBears.Modules.Users.Contracts.Api;

namespace RollForBears.Modules.Users.Controllers;
[ApiController]
[Route("api/[controller]")]
public class FriendsController : ControllerBase
{
    private readonly IFriendsApi _friendsApi;

    public FriendsController(IFriendsApi friendsApi)
    {
        _friendsApi = friendsApi;
    }
    [HttpGet]
    public async Task<IActionResult> GetFriendsAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var userUuid = GetUuidIfLoggedIn();
        
        var friends = await _friendsApi.GetFriendsAsync(userUuid, cancellationToken);
        return Ok(new
        {
            FriendList = friends
        });
    }
    
    [HttpGet("requests")]
    public async Task<IActionResult> GetFriendRequests(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var userUuid = GetUuidIfLoggedIn();
        
        var requests = await _friendsApi.GetFriendRequestsAsync(userUuid, cancellationToken);
        return Ok(new
        {
            Incoming = requests.IncomingFriendRequests,
            Outgoing = requests.OutgoingFriendRequests
        });
    }

    [HttpGet("{userUuid:guid}")]
    public async Task<IActionResult> GetFriendRequest([FromRoute]Guid userUuid, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        GetUuidIfLoggedIn();
        
        var friends = await _friendsApi.GetFriendsAsync(userUuid, cancellationToken);
        return Ok(new
        {
            FriendList = friends
        });
    }
    
    [HttpPost("{friendUuid:guid}")]
    public async Task<IActionResult> SendFriendRequestAsync([FromRoute] Guid friendUuid, 
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var userUuid = GetUuidIfLoggedIn();
        
        await _friendsApi.SendFriendInviteAsync(userUuid, friendUuid, cancellationToken);
        return Ok("Friend request sent successfully");
    }
    
    [HttpPost("username/{username}")]
    public async Task<IActionResult> SendFriendRequestByUsernameAsync([FromRoute] string username, 
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var userUuid = GetUuidIfLoggedIn();
        
        await _friendsApi.SendFriendInviteByUsernameAsync(userUuid, username, cancellationToken);
        return Ok("Friend request sent successfully");
    }

    [HttpPost("accept/{friendUuid:guid}")]
    public async Task<IActionResult> AcceptFriendRequestAsync([FromRoute] Guid friendUuid, 
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var userUuid = GetUuidIfLoggedIn();
        
        await _friendsApi.AcceptFriendRequestAsync(userUuid, friendUuid, cancellationToken);
        return Ok("You are friends now");
    }

    [HttpDelete("reject/{friendUuid:guid}")]
    public async Task<IActionResult> RejectFriendRequestAsync([FromRoute] Guid friendUuid, 
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var userUuid = GetUuidIfLoggedIn();
        
        await _friendsApi.RejectFriendAsync(userUuid, friendUuid, cancellationToken);
        return Ok("Friend request rejected");
    }
    
    [HttpDelete("remove/{friendUuid:guid}")]
    public async Task<IActionResult> RemoveFriendAsync([FromRoute] Guid friendUuid, 
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var userUuid = GetUuidIfLoggedIn();
        
        await _friendsApi.RejectFriendAsync(userUuid, friendUuid, cancellationToken);
        return Ok("Friend removed");
    }
    
    private Guid GetUuidIfLoggedIn()
    {
        var uuid = Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? Guid.Empty.ToString());
        if (uuid == Guid.Empty)
        {
            throw new UnauthorizedAccessException("You are not logged in");
        }
        return uuid;
    }
}