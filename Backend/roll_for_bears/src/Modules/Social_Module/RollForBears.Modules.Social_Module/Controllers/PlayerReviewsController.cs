using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RollForBears.Modules.Social_Module.Contracts.Api;
using RollForBears.Modules.Social_Module.Contracts.DTOs;

namespace RollForBears.Modules.Social_Module.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlayerReviewsController : ControllerBase
{
    private readonly IPlayerReviewsApi _playerReviewsApi;
    //TODO: add profile pictures to reviewDTO
    public PlayerReviewsController(IPlayerReviewsApi playerReviewsApi)
    {
        _playerReviewsApi = playerReviewsApi;
    }
    
    [HttpGet("from/{userId}")]
    public async Task<IActionResult> GetPlayerReviewsFromUser([FromRoute] string userId, 
        CancellationToken cancellationToken, [FromQuery] int page=1, [FromQuery] int pageSize=10)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (page <= 0)
        {
            return BadRequest("Page number cannot be less than or equal to zero");
        }
        if (pageSize <= 0)
        {
            return BadRequest("Page size cannot be less than or equal to zero");
        }
        if (!Guid.TryParse(userId, out var userUuid)) return BadRequest("Invalid user identifier");
        var playerReviews = await _playerReviewsApi.GetPlayerReviewsFromUserAsync(userUuid, page, pageSize, cancellationToken);
        return Ok(playerReviews);
    }
    
    [HttpGet("about/{userId}")]
    public async Task<IActionResult> GetSessionReviewsAboutUser([FromRoute] string userId,
        CancellationToken cancellationToken, int page = 1, int pageSize = 10)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (page <= 0)
        {
            return BadRequest("Page number cannot be less than or equal to zero");
        }
        if (pageSize <= 0)
        {
            return BadRequest("Page size cannot be less than or equal to zero");
        }
        if (!Guid.TryParse(userId, out var userUuid)) return BadRequest("Invalid user identifier");
        var sessionReviews = await _playerReviewsApi.GetPlayerReviewsAboutUserAsync(userUuid, page, pageSize, cancellationToken);
        return Ok(sessionReviews);
    }
    
    [HttpGet("score/{userId}")]
    public async Task<IActionResult> GetUserStarScore([FromRoute] string userId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!Guid.TryParse(userId, out var userUuid)) return BadRequest("Invalid user identifier");
        var score = await _playerReviewsApi.CalculateAverageStarScoreOfUserAsync(userUuid, cancellationToken);
        return Ok(score);
    }
    
    [HttpGet("{reviewId}", Name = "GetSpecificPlayerReview")]
    public async Task<IActionResult> GetSpecificPlayerReviewAsync([FromRoute] string reviewId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!Guid.TryParse(reviewId, out var reviewUuid)) return BadRequest("Invalid review identifier");
        var specific = await _playerReviewsApi.GetSpecificReviewAsync(reviewUuid, cancellationToken);
        return Ok(specific);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreatePlayerReview([FromBody] PlayerReviewCreateRequestDto request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var loggedInUser = GetUuidIfLoggedIn();
        var createdUuid = await _playerReviewsApi.CreatePlayerReviewAsync(loggedInUser, request, cancellationToken);
        return CreatedAtRoute("GetSpecificPlayerReview", new { reviewId = createdUuid.ToString()}, createdUuid);
    }

    [HttpPut("{reviewId}")]
    public async Task<IActionResult> UpdatePlayerReview([FromRoute] string reviewId, 
        [FromBody] PlayerReviewUpdateRequestDto request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var loggedInUser = GetUuidIfLoggedIn();
        if (!Guid.TryParse(reviewId, out var reviewUuid)) return BadRequest("Invalid review identifier");
        var updatedReview = await _playerReviewsApi.UpdatePlayerReviewAsync(reviewUuid, loggedInUser, 
            request, cancellationToken);
        var uri = new Uri(Url.Link("GetSpecificPlayerReview", new { reviewId = updatedReview.ToString() }) ?? string.Empty);
        Response.Headers.Append("Location", uri.AbsoluteUri);
        return Ok(updatedReview);
    }

    [HttpDelete("{reviewId}")]
    public async Task<IActionResult> RemovePlayerReview([FromRoute] string reviewId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var loggedInUser = GetUuidIfLoggedIn();
        if (!Guid.TryParse(reviewId, out var reviewUuid)) return BadRequest("Invalid review identifier");
        await _playerReviewsApi.DeletePlayerReviewAsync(reviewUuid, loggedInUser, cancellationToken);
        return NoContent();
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