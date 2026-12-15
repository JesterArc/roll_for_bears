using RollForBears.Modules.Social_Module.Contracts.DTOs;

namespace RollForBears.Modules.Social_Module.Contracts.Api;

public interface ISessionReviewsApi
{
    public Task<List<SessionReviewDto>> GetSessionReviewsFromUserAsync(Guid userUuid, int page, int pageSize, 
        CancellationToken cancellationToken);
}