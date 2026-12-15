using System.ComponentModel.DataAnnotations;

namespace RollForBears.Modules.Social_Module.Contracts.DTOs;

public class ReviewCreateRequestDto
{
    [Required]
    public double StarScore { get; set; }
    
    
    public virtual (bool, string) IsValidReviewDto()
    {
        if (StarScore % 0.5 != 0 || StarScore < 1 || StarScore > 5)
        {
            return (false, "Star score must be a multiple of 0.5 between 1 and 5");
        }
        return (true, "");
    }
}

public class PlayerReviewCreateRequestDto : ReviewCreateRequestDto
{
    [MaxLength(500)]
    [Required]
    public string ReviewText { get; set; } = null!;
    [MaxLength(30)]
    [Required]
    public string Title { get; set; } = null!;
    
    public override (bool, string) IsValidReviewDto()
    {
        var baseCheck = base.IsValidReviewDto();
        
        if (!baseCheck.Item1)
        {
            return baseCheck;
        }
        if (string.IsNullOrWhiteSpace(Title))
        {
            return (false, "Title is required");
        }
        return string.IsNullOrWhiteSpace(ReviewText) ? (false, "ReviewText is required") : (true, "");
    }
}

public class SessionReviewCreateRequestDto : ReviewCreateRequestDto
{
    //TODO: fill this out when we are 100% sure which table is the association made with
}