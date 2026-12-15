using RollForBears.Modules.Social_Module.Contracts.DTOs;

namespace RollForBears.Modules.Social_Module.Contracts.Api;

public interface IPlayerReviewsApi
{
    public Task<List<PlayerReviewDto>> GetPlayerReviewsFromUserAsync(Guid userUuid, int page, int pageSize, 
        CancellationToken cancellationToken);
    public Task<List<PlayerReviewDto>> GetPlayerReviewsAboutUserAsync(Guid userUuid, int page, int pageSize,
        CancellationToken cancellationToken);
    public Task<double> CalculateAverageStarScoreOfUserAsync(Guid userUuid, CancellationToken cancellationToken);
    public Task<Guid> CreatePlayerReviewAsync(PlayerReviewCreateRequestDto dto, Guid reviewerUuid, Guid revieweeUuid, 
        CancellationToken cancellationToken);
    public Task<PlayerReviewDto> GetSpecificReviewAsync(Guid reviewUuid, CancellationToken cancellationToken);
}