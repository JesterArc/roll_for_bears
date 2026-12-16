using RollForBears.Modules.Social_Module.Contracts.DTOs;

namespace RollForBears.Modules.Social_Module.Contracts.Api;

public interface IPlayerReviewsApi
{
    public Task<List<PlayerReviewDto>> GetPlayerReviewsFromUserAsync(Guid userUuid, int page, int pageSize, 
        CancellationToken cancellationToken);
    public Task<List<PlayerReviewDto>> GetPlayerReviewsAboutUserAsync(Guid userUuid, int page, int pageSize,
        CancellationToken cancellationToken);
    public Task<double> CalculateAverageStarScoreOfUserAsync(Guid userUuid, CancellationToken cancellationToken);
    public Task<PlayerReviewDto> GetSpecificReviewAsync(Guid reviewUuid, CancellationToken cancellationToken);
    public Task<Guid> CreatePlayerReviewAsync(Guid reviewerUuid, PlayerReviewCreateRequestDto dto,  CancellationToken cancellationToken);
    public Task<Guid> UpdatePlayerReviewAsync(Guid reviewUuid, Guid reviewerUuid, PlayerReviewUpdateRequestDto dto, CancellationToken cancellationToken);
    public Task DeletePlayerReviewAsync(Guid reviewUuid, Guid reviewerUuid, CancellationToken cancellationToken);
}