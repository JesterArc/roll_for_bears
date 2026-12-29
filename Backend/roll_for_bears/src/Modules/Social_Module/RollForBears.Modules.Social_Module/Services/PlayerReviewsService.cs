using Microsoft.EntityFrameworkCore;
using RollForBears.Modules.Shared_Kernel;
using RollForBears.Modules.Shared_Kernel.Exceptions;
using RollForBears.Modules.Social_Module.Contracts.Api;
using RollForBears.Modules.Social_Module.Contracts.DTOs;
using RollForBears.Modules.Social_Module.Database;
using RollForBears.Modules.Social_Module.Models;
using RollForBears.Modules.Users.Contracts.Api;

namespace RollForBears.Modules.Social_Module.Services;

public class PlayerReviewsService : ValidatingServiceBase, IPlayerReviewsApi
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
        var creatorsProfilePicture = await _usersApi.GetProfilePictureAsync(userUuid, cancellationToken);
        return playerReviews.Select(pr => new PlayerReviewDto
        {
            ReviewText = pr.ReviewText, StarScore = pr.StarScore, Title = pr.Title,
            ReviewerUuid = userUuid, ReviewerUsername = usernames[userUuid],
            RevieweeUuid = pr.RevieweeUuid, RevieweeUsername = usernames[pr.RevieweeUuid],
            ProfilePicture = creatorsProfilePicture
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
        var reviewersUuids = playerReviews.Select(pr => pr.ReviewerUuid).ToList();
        var usernames = await _usersApi.GetUsernamesAsync(reviewersUuids.Append(userUuid).ToList(), cancellationToken);
        var creatorsCosmetics = await _usersApi.GetMultipleProfileCosmeticsAsync(
            reviewersUuids, cancellationToken);
        return playerReviews.Select(pr => new PlayerReviewDto
        {
            ReviewText = pr.ReviewText, StarScore = pr.StarScore, Title = pr.Title,
            ReviewerUuid = pr.ReviewerUuid, ReviewerUsername = usernames[pr.ReviewerUuid],
            RevieweeUuid = userUuid, RevieweeUsername = usernames[userUuid],
            ProfilePicture = creatorsCosmetics[pr.RevieweeUuid].ProfilePicture
        }).ToList();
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
        var profilePicture = await _usersApi.GetProfilePictureAsync(playerReview.ReviewerUuid, cancellationToken);
        return new PlayerReviewDto
        {
            ReviewText = playerReview.ReviewText, StarScore = playerReview.StarScore, Title = playerReview.Title,
            ReviewerUuid = playerReview.ReviewerUuid, ReviewerUsername = usernames[playerReview.ReviewerUuid],
            RevieweeUuid = playerReview.RevieweeUuid, RevieweeUsername = usernames[playerReview.RevieweeUuid],
            ProfilePicture = profilePicture
        };
    }
    
    public async Task<double> CalculateAverageStarScoreOfUserAsync(Guid userUuid, CancellationToken cancellationToken)
    {
        await _usersApi.CheckIfUserExistsAsync(userUuid, cancellationToken);
        var score = await _dbContext.PlayerReviews.AsNoTracking().Where(pr => pr.RevieweeUuid == userUuid)
            .Select(pr => pr.StarScore).ToListAsync(cancellationToken);
        return score.Count > 0 ? score.Average() : 0;
    }
    
    public async Task<Guid> CreatePlayerReviewAsync(Guid reviewerUuid, PlayerReviewCreateRequestDto dto, 
        CancellationToken cancellationToken)
    {
        // prevent self review
        if (dto.RevieweeUuid == reviewerUuid)
        {
            throw new BadRequestException("Reviewer and Reviewee cannot have the same Id");
        }
        await _usersApi.CheckIfUserExistsAsync(dto.RevieweeUuid, cancellationToken);
        await _usersApi.CheckIfUserExistsAsync(reviewerUuid, cancellationToken);
        // prevent multiple reviews from the same user about the same user
        var alreadyReviewed = await _dbContext.PlayerReviews.AsNoTracking()
            .AnyAsync(pr => pr.ReviewerUuid == reviewerUuid && pr.RevieweeUuid == dto.RevieweeUuid, cancellationToken);
        if (alreadyReviewed)
        {
            throw new BadRequestException("User already reviewed that user");
        }
        ValidateDto(dto);
        var time = DateTime.UtcNow;
        var review = new PlayerReview
        {
            ReviewUuid = Guid.NewGuid(),
            StarScore = dto.StarScore,
            Title = dto.Title,
            ReviewText = dto.ReviewText,
            ReviewerUuid = reviewerUuid,
            RevieweeUuid = dto.RevieweeUuid,
            CreatedAt = time,
            LastUpdatedAt = time
        };
        await _dbContext.AddAsync(review, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return review.ReviewUuid;
    }

    public async Task<Guid> UpdatePlayerReviewAsync(Guid reviewUuid, Guid reviewerUuid, PlayerReviewUpdateRequestDto dto,
        CancellationToken cancellationToken)
    {
        var original = await _dbContext.PlayerReviews
            .FirstOrDefaultAsync(pr => pr.ReviewUuid == reviewUuid, cancellationToken);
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

    public async Task DeletePlayerReviewAsync(Guid reviewUuid, Guid reviewerUuid, CancellationToken cancellationToken)
    {
        var review = await _dbContext.PlayerReviews.FirstOrDefaultAsync(pr => pr.ReviewUuid == reviewUuid, cancellationToken);
        if (review == null)
        {
            throw new NotFoundException("Review not found");
        }
        if (review.ReviewerUuid != reviewerUuid)
        {
            throw new AccessForbiddenException("Not authorized to remove review");
        }
        _dbContext.PlayerReviews.Remove(review);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}