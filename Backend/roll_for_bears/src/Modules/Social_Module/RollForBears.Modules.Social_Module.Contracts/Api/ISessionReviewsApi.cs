using RollForBears.Modules.Social_Module.Contracts.DTOs;

namespace RollForBears.Modules.Social_Module.Contracts.Api;

public interface ISessionReviewsApi
{
    public Task<List<SessionReviewDto>> GetSessionReviewsFromUserAsync(Guid userUuid, int page, int pageSize, 
        CancellationToken cancellationToken);
    public Task<SessionSpecificReviewDto> GetSpecificSessionReviewAsync(Guid reviewUuid, CancellationToken cancellationToken);
    public Task<List<SessionReviewDto>> GetSessionReviewsAboutSessionAsync(Guid sessionUuid, int page, int pageSize,
        CancellationToken cancellationToken);
    public Task<double> CalculateAverageStarScoreOfSessionAsync(Guid sessionUuid, CancellationToken cancellationToken);
    public Task<Guid> CreateSessionReviewAsync(Guid reviewerUuid, SessionReviewCreateRequestDto dto, CancellationToken cancellationToken);
    public Task<Guid> UpdateSessionReviewAsync(Guid reviewUuid, Guid reviewerUuid, SessionReviewUpdateRequestDto dto, CancellationToken cancellationToken);
    public Task DeleteSessionReviewAsync(Guid reviewUuid, Guid reviewerUuid, CancellationToken cancellationToken);
}