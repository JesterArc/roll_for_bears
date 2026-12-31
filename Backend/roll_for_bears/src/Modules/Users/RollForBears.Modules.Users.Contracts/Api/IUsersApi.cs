using Microsoft.AspNetCore.Http;
using RollForBears.Modules.Users.Contracts.DTOs;

namespace RollForBears.Modules.Users.Contracts.Api;

public interface IUsersApi
{
    Task RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken);
    Task<LoginResultDto> LoginAsync(LoginRequestDto request, string? tokenRequest, CancellationToken cancellationToken);
    Task<LoginResultDto> RefreshTokenAsync(string tokenRequest, CancellationToken cancellationToken);
    Task LogoutAsync(string tokenRequest, CancellationToken cancellationToken);
    Task<string?> GetPlayerUsernameAsync(Guid playerUuid, CancellationToken cancellationToken);
    Task<Dictionary<Guid, string>> GetUsernamesAsync(List<Guid> userUuids, CancellationToken cancellationToken);
    Task CheckIfUserExistsAsync(Guid userUuid, CancellationToken cancellationToken, string errorMessage="User not found");
    Task<ProfileInfoDto> GetProfileInfoAsync(Guid userUuid, CancellationToken cancellationToken); 
    Task<(bool, string)> IsFileValidAsync(IFormFile file, CancellationToken cancellationToken);
    Task UploadProfilePictureAsync(Guid userUuid,  IFormFile file, CancellationToken cancellationToken);
    Task ChangeBannerColorAsync(Guid userUuid, BannerColorDto hexcode, CancellationToken cancellationToken);
    Task ChangePasswordAsync(Guid userUuid, ChangePasswordDto passwordDto, CancellationToken cancellationToken);
    Task <byte[]?> GetProfilePictureAsync(Guid userUuid, CancellationToken cancellationToken);
    Task <ProfileCosmeticsDto> GetProfileCosmeticsAsync(Guid userUuid, CancellationToken cancellationToken);
    Task <List<ProfileInfoDto>> GetProfileInfosAsync(List<Guid> userUuids, CancellationToken cancellationToken);
    Task <Dictionary<Guid, UsernamePictureDto>> GetUsernamesAndPicturesAsync(List<Guid> userUuids, CancellationToken cancellationToken);
    Task <Dictionary<Guid, byte[]?>> GetProfilePicturesAsync(List<Guid> userUuids, CancellationToken cancellationToken);
}