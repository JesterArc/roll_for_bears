using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using RollForBears.Modules.Users.Contracts.Api;
using RollForBears.Modules.Users.Contracts.DTOs;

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
    // TODO: add an endpoint to get specified user's friendlist
    // TODO: rename the endpoint templates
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

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetFriendRequest(string userId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        GetUuidIfLoggedIn();
        if (!Guid.TryParse(userId, out var targetUserUuid)) return BadRequest("Invalid user identifier");
        
        var friends = await _friendsApi.GetFriendsAsync(targetUserUuid, cancellationToken);
        return Ok(new
        {
            FriendList = friends
        });
    }
    
    [HttpPost]
    public async Task<IActionResult> SendFriendRequestAsync([FromBody] FriendRequestGetDto requestGet, 
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var userUuid = GetUuidIfLoggedIn();
        
        await _friendsApi.SendFriendInviteAsync(userUuid, requestGet.FriendUuid, cancellationToken);
        return Ok("Friend request sent successfully");
    }
    
    [HttpPost("username")]
    public async Task<IActionResult> SendFriendRequestByUsernameAsync([FromBody] FriendRequestByUsernameGetDto requestGet, 
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var userUuid = GetUuidIfLoggedIn();
        
        await _friendsApi.SendFriendInviteByUsernameAsync(userUuid, requestGet.Username, cancellationToken);
        return Ok("Friend request sent successfully");
    }

    [HttpPut]
    public async Task<IActionResult> AcceptFriendRequestAsync([FromBody] FriendRequestGetDto requestGet, 
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var userUuid = GetUuidIfLoggedIn();
        
        await _friendsApi.AcceptFriendRequestAsync(userUuid, requestGet.FriendUuid, cancellationToken);
        return Ok("You are friends now");
    }

    [HttpDelete("reject")]
    public async Task<IActionResult> RejectFriendRequestAsync([FromBody] FriendRequestGetDto requestGet, 
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var userUuid = GetUuidIfLoggedIn();
        
        await _friendsApi.RejectFriendAsync(userUuid, requestGet.FriendUuid, cancellationToken);
        return Ok("Friend request rejected");
    }
    
    [HttpDelete("remove")]
    public async Task<IActionResult> RemoveFriendAsync([FromBody] FriendRequestGetDto requestGet, 
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var userUuid = GetUuidIfLoggedIn();
        
        await _friendsApi.RejectFriendAsync(userUuid, requestGet.FriendUuid, cancellationToken);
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