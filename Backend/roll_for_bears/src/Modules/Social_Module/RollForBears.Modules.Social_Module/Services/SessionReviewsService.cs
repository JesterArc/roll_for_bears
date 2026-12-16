using Microsoft.EntityFrameworkCore;
using RollForBears.Modules.Shared_Kernel;
using RollForBears.Modules.Shared_Kernel.Exceptions;
using RollForBears.Modules.Social_Module.Contracts.Api;
using RollForBears.Modules.Social_Module.Contracts.DTOs;
using RollForBears.Modules.Social_Module.Database;
using RollForBears.Modules.Users.Contracts.Api;

namespace RollForBears.Modules.Social_Module.Services;

public class SessionReviewsService : ValidatingServiceBase, ISessionReviewsApi
{
    private readonly ReviewsDbContext _dbContext;
    private readonly IUsersApi _usersApi;
    
    public SessionReviewsService(ReviewsDbContext dbContext, IUsersApi usersApi)
    {
        _dbContext = dbContext;
        _usersApi = usersApi;
    }
    
    public async Task<List<SessionReviewDto>> GetSessionReviewsFromUserAsync(Guid userUuid, int page, int pageSize, 
        CancellationToken cancellationToken)
    {
        await _usersApi.CheckIfUserExistsAsync(userUuid, cancellationToken);
        
        var sessionReviews = await _dbContext.SessionReviews.AsNoTracking()
            .Where(sr => sr.ReviewerUuid == userUuid)
            .OrderBy(sr => sr.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        
        var username = await _usersApi.GetPlayerUsernameAsync(userUuid, cancellationToken);

        if (username != null)
        {
            return sessionReviews.Select(pr => new SessionReviewDto
            {
                ReviewText = pr.ReviewText, StarScore = pr.StarScore, Title = pr.Title,
                ReviewerUuid = userUuid, ReviewerUsername = username
            }).ToList();
        }
        throw new NotFoundException("User not found");
    }
}