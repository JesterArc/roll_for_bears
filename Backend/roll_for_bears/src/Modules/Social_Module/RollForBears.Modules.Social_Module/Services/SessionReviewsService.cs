using Microsoft.EntityFrameworkCore;
using RollForBears.Modules.Sessions.Contracts.Api;
using RollForBears.Modules.Shared_Kernel;
using RollForBears.Modules.Shared_Kernel.Exceptions;
using RollForBears.Modules.Social_Module.Contracts.Api;
using RollForBears.Modules.Social_Module.Contracts.DTOs;
using RollForBears.Modules.Social_Module.Database;
using RollForBears.Modules.Social_Module.Models;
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
        var profilePicture = await _usersApi.GetProfilePictureAsync(userUuid, cancellationToken);
        return sessionReviews.Select(sr => new SessionReviewDto
        {
            ReviewText = sr.ReviewText, StarScore = sr.StarScore, Title = sr.Title,
            ReviewerUuid = userUuid, ReviewerUsername = username, SessionUuid = sr.SessionUuid,
            ProfilePicture = profilePicture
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
        var profileInfo = await _usersApi.GetProfileInfoAsync(sessionReview.ReviewerUuid, cancellationToken);

        return new SessionSpecificReviewDto
        {
            ReviewText = sessionReview.ReviewText, StarScore = sessionReview.StarScore, Title = sessionReview.Title,
            ReviewerUuid = sessionReview.ReviewerUuid, ReviewerUsername = profileInfo.Username,
            SessionUuid = sessionReview.SessionUuid, Attendance = attendanceCount,
            ProfilePicture = profileInfo.ProfilePicture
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

        var profileInfos = await _usersApi.GetProfileInfosAsync(
            sessionReviews.Select(sr => sr.ReviewerUuid).ToList(), cancellationToken
        );
        var dict = profileInfos
            .ToDictionary(p => p.ProfileUuid, p => new { p.Username, p.ProfilePicture });
        return sessionReviews.Select(sr => new SessionReviewDto
        {
            ReviewText = sr.ReviewText, StarScore = sr.StarScore, Title = sr.Title,
            ReviewerUuid = sr.ReviewerUuid, ReviewerUsername = dict[sr.ReviewerUuid].Username,
            SessionUuid = sr.SessionUuid, ProfilePicture = dict[sr.ReviewerUuid].ProfilePicture
        }).ToList();
    }

    public async Task<double> CalculateAverageStarScoreOfSessionAsync(Guid sessionUuid, CancellationToken cancellationToken)
    {
        await _sessionApi.CheckIfSessionExistsAsync(sessionUuid, cancellationToken);
        var result = await _dbContext.SessionReviews.AsNoTracking().Where(sr => sr.SessionUuid == sessionUuid)
                .Select(sr => sr.StarScore).ToListAsync(cancellationToken);
        return result.Count > 0 ? result.Average() : 0;
    }

    public async Task<Guid> CreateSessionReviewAsync(Guid reviewerUuid, SessionReviewCreateRequestDto dto, CancellationToken cancellationToken)
    {
        await _usersApi.CheckIfUserExistsAsync(reviewerUuid, cancellationToken);
        var owner = await _sessionApi.GetSessionOwnerUuidAsync(dto.SessionUuid, cancellationToken);
        if (owner == Guid.Empty)
        {
            throw new NotFoundException("Session not found");
        }
        if (owner == reviewerUuid)
        {
            throw new AccessForbiddenException("Cannot review owned session");
        }
        var countAttendance = await _gameplayApi.GetAttendanceCountAsync(reviewerUuid, dto.SessionUuid, cancellationToken);
        if (countAttendance == 0)
        {
            throw new AccessForbiddenException("Cannot review session user had not played in");
        }
        var alreadyReviewed = await _dbContext.SessionReviews.AsNoTracking()
            .AnyAsync(sr => sr.SessionUuid == dto.SessionUuid && sr.ReviewerUuid == reviewerUuid, cancellationToken);
        if (alreadyReviewed)
        {
            throw new BadRequestException("User already reviewed that session");
        }
        ValidateDto(dto);
        var time = DateTime.UtcNow;
        var review = new SessionReview
        {
            ReviewUuid = Guid.NewGuid(),
            StarScore = dto.StarScore,
            Title = dto.Title,
            ReviewText = dto.ReviewText,
            ReviewerUuid = reviewerUuid,
            SessionUuid = dto.SessionUuid,
            CreatedAt = time,
            LastUpdatedAt = time
        };
        _dbContext.SessionReviews.Add(review);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return review.ReviewUuid;
    }

    public async Task<Guid> UpdateSessionReviewAsync(Guid reviewUuid, Guid reviewerUuid, SessionReviewUpdateRequestDto dto,
        CancellationToken cancellationToken)
    {
        var original = await _dbContext.SessionReviews.FirstOrDefaultAsync(sr => sr.ReviewUuid == reviewUuid, cancellationToken);
        if (original == null)
        {
            throw new NotFoundException("Review not found");
        }
        if (original.ReviewerUuid != reviewerUuid)
        {
            throw new AccessForbiddenException("Not authorized to modify review");
        }
        ValidateDto(dto);
        original.StarScore = dto.StarScore;
        original.Title = dto.Title;
        original.ReviewText = dto.ReviewText;
        original.LastUpdatedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return reviewUuid;
    }
    
    public async Task DeleteSessionReviewAsync(Guid reviewUuid, Guid reviewerUuid, CancellationToken cancellationToken)
    {
        var review = await _dbContext.SessionReviews.FirstOrDefaultAsync(sr => sr.ReviewUuid == reviewUuid, cancellationToken);
        if (review == null)
        {
            throw new NotFoundException("Review not found");
        }
        if (review.ReviewerUuid != reviewerUuid)
        {
            throw new AccessForbiddenException("Not authorized to remove review");
        }
        _dbContext.SessionReviews.Remove(review);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}