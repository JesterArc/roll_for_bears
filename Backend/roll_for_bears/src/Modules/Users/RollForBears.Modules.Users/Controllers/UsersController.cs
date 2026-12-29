using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RollForBears.Modules.Users.Contracts.Api;
using RollForBears.Modules.Users.Contracts.DTOs;

namespace RollForBears.Modules.Users.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UsersController : ControllerBase
{
    private readonly IUsersApi _usersApi;
    private const long MaxFileSize = 3 * 1024 * 1024;
    public UsersController(IUsersApi usersApi)
    {
        _usersApi = usersApi;
    }
    
    [HttpPost("register")]
    public async Task<ActionResult> RegisterAsync([FromBody] RegisterRequestDto request, 
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await _usersApi.RegisterAsync(request, cancellationToken);
        return Ok();
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResultDto>> LoginAsync([FromBody] LoginRequestDto request, 
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var token = Request.Cookies["refreshToken"];
        var result = await _usersApi.LoginAsync(request, token, cancellationToken);
        AddRefreshTokenCookie(result.RefreshToken);
        return Ok(new
        {
            result.Uuid,
            result.Username,
            result.AccessToken,
        });
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<LoginResultDto>> RefreshTokenAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var token = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(token))
            return Unauthorized();
        var result = await _usersApi.RefreshTokenAsync(token, cancellationToken);
        AddRefreshTokenCookie(result.RefreshToken);
        return Ok(result);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> LogoutAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var token = Request.Cookies["refreshToken"];
        if (!string.IsNullOrEmpty(token))
        {
            await _usersApi.LogoutAsync(token, cancellationToken);
        }
        
        Response.Cookies.Delete("refreshToken",
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = false,
                    SameSite = SameSiteMode.Lax,
                    Path = "/"
                }
            );
        
        return NoContent();
    }

    [HttpGet("{userUuid}")]
    public async Task<IActionResult> GetUserProfileInfo([FromRoute] string userUuid,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        GetUuidIfLoggedIn();
        if (!Guid.TryParse(userUuid, out var targetUserUuid)) return BadRequest("Invalid user identifier");
        var result = await _usersApi.GetProfileInfoAsync(targetUserUuid, cancellationToken);
        return Ok(result);
        // return File(result.ProfilePicture ?? [], "image/png", "test.png");
    }

    [HttpPut("password")]
    public async Task<IActionResult> ChangePasswordAsync([FromBody] ChangePasswordDto dto,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var userUuid = GetUuidIfLoggedIn();
        await _usersApi.ChangePasswordAsync(userUuid, dto, cancellationToken);
        return Ok("Password was updated");
    }
    [HttpPut("picture")]
    [RequestSizeLimit(MaxFileSize + 64 * 1024)]
    public async Task<IActionResult> UploadProfilePicture([FromForm] IFormFile file,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = GetUuidIfLoggedIn();
        await _usersApi.UploadProfilePictureAsync(user, file, cancellationToken);
        return Ok("Profile picture updated successfully");
    }

    [HttpPut("banner")]
    public async Task<IActionResult> ChangeBannerColor([FromBody] BannerColorDto bannerColor,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = GetUuidIfLoggedIn();
        await _usersApi.ChangeBannerColorAsync(user, bannerColor, cancellationToken);
        return Ok("Banner color updated successfully");
    }
    
    private void AddRefreshTokenCookie(string token)
    {
        Response.Cookies.Append("refreshToken", token,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddHours(48),
                Path = "/"
            });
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