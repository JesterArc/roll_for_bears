using Microsoft.AspNetCore.Mvc;
using RollForBears.Modules.Sessions.Contracts.Api;

namespace RollForBears.Modules.Sessions.Controllers;

[ApiController]
[Route("api/[Controller]")]
public sealed class GameplayController : ControllerBase
{
    private IGameplayApi _gameplayApi;

    public GameplayController(IGameplayApi gameplayApi)
    {
        _gameplayApi = gameplayApi;
    }

    [HttpGet("info/{sessionId}")]
    public async Task<IActionResult> GetSessionGameInfoAsync(string sessionId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!Guid.TryParse(sessionId, out var sessionUuid)) return BadRequest("Invalid session identifier");
        var result = await _gameplayApi.GetSessionGameInfosAsync(sessionUuid, cancellationToken);
        return Ok(result);
    }
}