using Microsoft.AspNetCore.Mvc;
using RollForBears.Modules.Social_Module.Contracts.Api;
using RollForBears.Modules.Social_Module.Contracts.DTOs;

namespace RollForBears.Modules.Social_Module.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SessionReviewsController : ControllerBase
{
    private readonly ISessionReviewsApi _sessionReviewsApi;

    public SessionReviewsController(ISessionReviewsApi sessionReviewsApi)
    {
        _sessionReviewsApi = sessionReviewsApi;
    }

    [HttpGet("from/{userId}")]
    public async Task<IActionResult> GetSessionReviewsFromUserAsync([FromRoute] string userId,
        CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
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
        var playerReviews = await _sessionReviewsApi.GetSessionReviewsFromUserAsync(userUuid, page, pageSize, cancellationToken);
        return Ok(playerReviews);
    }

    [HttpGet("about/{sessionId}")]
    public async Task<IActionResult> GetSessionReviewsAboutSessionAsync([FromRoute] string sessionId,
        CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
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
        if (!Guid.TryParse(sessionId, out var sessionUuid)) return BadRequest("Invalid session identifier");
        var result = await _sessionReviewsApi.GetSessionReviewsAboutSessionAsync(sessionUuid, page, pageSize, cancellationToken);
        return Ok(result);
    }

    [HttpGet("score/{sessionId}")]
    public async Task<IActionResult> GetSessionAverageScoreAsync([FromRoute] string sessionId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!Guid.TryParse(sessionId, out var sessionUuid)) return BadRequest("Invalid session identifier");
        var result = await _sessionReviewsApi.CalculateAverageStarScoreOfSessionAsync(sessionUuid, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{reviewId}", Name = "GetSpecificSessionReview")]
    public async Task<IActionResult> GetSpecificSessionReviewAsync([FromRoute] string reviewId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!Guid.TryParse(reviewId, out var reviewUuid)) return BadRequest("Invalid review identifier");
        var result = await _sessionReviewsApi.GetSpecificSessionReviewAsync(reviewUuid, cancellationToken);
        return Ok(result);
    }
}