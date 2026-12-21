using Microsoft.EntityFrameworkCore;
using RollForBears.Modules.Sessions.Contracts.Api;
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
    private readonly IGameplayApi _gameplayApi;
    private readonly ISessionsApi _sessionApi;
    
    public SessionReviewsService(ReviewsDbContext dbContext, IUsersApi usersApi, IGameplayApi gameplayApi, ISessionsApi sessionApi)
    {
        _dbContext = dbContext;
        _usersApi = usersApi;
        _gameplayApi = gameplayApi;
        _sessionApi = sessionApi;
    }
    
    public async Task<List<SessionReviewDto>> GetSessionReviewsFromUserAsync(Guid userUuid, int page, int pageSize, 
        CancellationToken cancellationToken)
    {
        var username = await _usersApi.GetPlayerUsernameAsync(userUuid, cancellationToken);
        if (username == null)
        {
            throw new NotFoundException("User not found");
        }
        
        var sessionReviews = await _dbContext.SessionReviews.AsNoTracking()
            .Where(sr => sr.ReviewerUuid == userUuid)
            .OrderBy(sr => sr.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        
        return sessionReviews.Select(sr => new SessionReviewDto
        {
            ReviewText = sr.ReviewText, StarScore = sr.StarScore, Title = sr.Title,
            ReviewerUuid = userUuid, ReviewerUsername = username, SessionUuid = sr.SessionUuid,
        }).ToList();
    }

    public async Task<SessionSpecificReviewDto> GetSpecificSessionReviewAsync(Guid reviewUuid, CancellationToken cancellationToken)
    {
        var sessionReview = await _dbContext.SessionReviews.AsNoTracking()
            .Where(sr => sr.ReviewUuid == reviewUuid)
            .FirstOrDefaultAsync(cancellationToken);

        if (sessionReview == null)
        {
            throw new NotFoundException("Review not found");
        }
        
        var attendanceCount = await _gameplayApi.GetAttendanceCountAsync(sessionReview.ReviewerUuid, sessionReview.SessionUuid, cancellationToken);
        var username = await _usersApi.GetPlayerUsernameAsync(sessionReview.ReviewerUuid, cancellationToken) ?? "";

        return new SessionSpecificReviewDto
        {
            ReviewText = sessionReview.ReviewText, StarScore = sessionReview.StarScore, Title = sessionReview.Title,
            ReviewerUuid = sessionReview.ReviewerUuid, ReviewerUsername = username,
            SessionUuid = sessionReview.SessionUuid, Attendance = attendanceCount
        };
    }

    public async Task<List<SessionReviewDto>> GetSessionReviewsAboutSessionAsync(Guid sessionUuid, int page, int pageSize, CancellationToken cancellationToken)
    {
        var sessionReviews = await _dbContext.SessionReviews.AsNoTracking()
            .Where(sr => sr.SessionUuid == sessionUuid)
            .OrderBy(sr => sr.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var usernames = await _usersApi.GetUsernamesAsync(
            sessionReviews.Select(sr => sr.ReviewerUuid).ToList(), cancellationToken
        );
        
        return sessionReviews.Select(sr => new SessionReviewDto
        {
            ReviewText = sr.ReviewText, StarScore = sr.StarScore, Title = sr.Title,
            ReviewerUuid = sr.ReviewerUuid, ReviewerUsername = usernames.GetValueOrDefault(sr.ReviewerUuid, ""), 
            SessionUuid = sr.SessionUuid
        }).ToList();
    }

    public async Task<double> CalculateAverageStarScoreOfSessionAsync(Guid sessionUuid, CancellationToken cancellationToken)
    {
        await _sessionApi.CheckIfSessionExistsAsync(sessionUuid, cancellationToken);
        var result = await _dbContext.SessionReviews.AsNoTracking().Where(sr => sr.SessionUuid == sessionUuid)
                .Select(sr => sr.StarScore).ToListAsync(cancellationToken);
        return result.Count > 0 ? result.Average() : 0;
    }
}