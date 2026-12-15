using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using RollForBears.Modules.Shared_Kernel.Exceptions;
using RollForBears.Modules.Social_Module.Contracts.Api;
using RollForBears.Modules.Social_Module.Contracts.DTOs;
using RollForBears.Modules.Social_Module.Database;
using RollForBears.Modules.Social_Module.Models;
using RollForBears.Modules.Users.Contracts.Api;

namespace RollForBears.Modules.Social_Module.Services;

public class PlayerReviewsService : IPlayerReviewsApi
{
    private readonly ReviewsDbContext _dbContext;
    private readonly IUsersApi _usersApi;
    
    public PlayerReviewsService(ReviewsDbContext dbContext, IUsersApi usersApi)
    {
        _dbContext = dbContext;
        _usersApi = usersApi;
    }
    
    public async Task<List<PlayerReviewDto>> GetPlayerReviewsFromUserAsync(Guid userUuid, int page, int pageSize, 
        CancellationToken cancellationToken)
    {
        await _usersApi.CheckIfUserExistsAsync(userUuid, cancellationToken);
        
        var playerReviews = await _dbContext.PlayerReviews.AsNoTracking()
            .Where(pr => pr.ReviewerUuid == userUuid)
            .OrderBy(pr => pr.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        
        var uuids = playerReviews.Select(pr => pr.RevieweeUuid).Append(userUuid).ToList();
        
        var usernames = await _usersApi.GetUsernamesAsync(uuids, cancellationToken);
        
        return playerReviews.Select(pr => new PlayerReviewDto
        {
            ReviewText = pr.ReviewText, StarScore = pr.StarScore, Title = pr.Title,
            ReviewerUuid = userUuid, ReviewerUsername = usernames[userUuid],
            RevieweeUuid = pr.RevieweeUuid, RevieweeUsername = usernames[pr.RevieweeUuid]
        }).ToList();
    }

    public async Task<List<PlayerReviewDto>> GetPlayerReviewsAboutUserAsync(Guid userUuid, int page, int pageSize, CancellationToken cancellationToken)
    {
        await _usersApi.CheckIfUserExistsAsync(userUuid, cancellationToken);
        
        var playerReviews = await _dbContext.PlayerReviews.AsNoTracking()
            .Where(pr => pr.RevieweeUuid == userUuid)
            .OrderBy(pr => pr.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        
        var uuids = playerReviews.Select(pr => pr.ReviewerUuid).Append(userUuid).ToList();
        
        var usernames = await _usersApi.GetUsernamesAsync(uuids, cancellationToken);
        
        return playerReviews.Select(pr => new PlayerReviewDto
        {
            ReviewText = pr.ReviewText, StarScore = pr.StarScore, Title = pr.Title,
            ReviewerUuid = pr.ReviewerUuid, ReviewerUsername = usernames[pr.ReviewerUuid],
            RevieweeUuid = userUuid, RevieweeUsername = usernames[userUuid]
        }).ToList();
    }

    public async Task<double> CalculateAverageStarScoreOfUserAsync(Guid userUuid, CancellationToken cancellationToken)
    {
        await _usersApi.CheckIfUserExistsAsync(userUuid, cancellationToken);
        
        var score = await _dbContext.PlayerReviews.AsNoTracking().Where(pr => pr.RevieweeUuid == userUuid)
            .Select(pr => pr.StarScore).ToListAsync(cancellationToken);

        return score.Count != 0 ? score.Average() : 0;
    }

    public async Task<PlayerReviewDto> GetSpecificReviewAsync(Guid reviewUuid, CancellationToken cancellationToken)
    {
        var playerReview = await _dbContext.PlayerReviews.AsNoTracking()
            .Where(pr => pr.ReviewUuid == reviewUuid)
            .FirstOrDefaultAsync(cancellationToken);

        if (playerReview == null)
        {
            throw new NotFoundException("Review not found");
        }
        
        var usernames = await _usersApi
            .GetUsernamesAsync([playerReview.ReviewerUuid, playerReview.RevieweeUuid], cancellationToken);
        
        return new PlayerReviewDto
        {
            ReviewText = playerReview.ReviewText, StarScore = playerReview.StarScore, Title = playerReview.Title,
            ReviewerUuid = playerReview.ReviewerUuid, ReviewerUsername = usernames[playerReview.ReviewerUuid],
            RevieweeUuid = playerReview.RevieweeUuid, RevieweeUsername = usernames[playerReview.RevieweeUuid]
        };
    }
    
    public async Task<Guid> CreatePlayerReviewAsync(PlayerReviewCreateRequestDto dto, Guid reviewerUuid, Guid revieweeUuid,
        CancellationToken cancellationToken)
    {
        // prevent self review
        if (revieweeUuid == reviewerUuid)
        {
            throw new BadRequestException("Reviewer and Reviewee cannot have the same Id");
        }
        
        await _usersApi.CheckIfUserExistsAsync(revieweeUuid, cancellationToken);
        await _usersApi.CheckIfUserExistsAsync(reviewerUuid, cancellationToken);

        // prevent multiple reviews from the same user about the same user
        var alreadyReviewed = await _dbContext.PlayerReviews.AsNoTracking()
            .AnyAsync(pr => pr.ReviewerUuid == reviewerUuid && pr.RevieweeUuid == revieweeUuid, cancellationToken);
        
        if (alreadyReviewed)
        {
            throw new BadRequestException("User already reviewed that user");
        }

        var isValid = dto.IsValidReviewDto();
        
        if (!isValid.Item1)
        {
            throw new BadRequestException(isValid.Item2);
        }
        
        var time = DateTime.UtcNow;
        
        var review = new PlayerReview
        {
            ReviewUuid = Guid.NewGuid(),
            StarScore = dto.StarScore,
            Title = dto.Title,
            ReviewText = dto.ReviewText,
            ReviewerUuid = reviewerUuid,
            RevieweeUuid = revieweeUuid,
            CreatedAt = time,
            LastUpdatedAt = time
        };
        
        await _dbContext.AddAsync(review, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return review.ReviewUuid;
    }
}