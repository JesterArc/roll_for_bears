using System.ComponentModel.DataAnnotations;

namespace RollForBears.Modules.Social_Module.Contracts.DTOs;

public record ReviewDto
{
    [Required]
    public double StarScore { get; set; }
    [Required]
    public Guid ReviewerUuid { get; set; }
    [Required]
    public string ReviewerUsername { get; set; } = null!;
    //TODO: when cosmetics added, add user pfp here
}

public record PlayerReviewDto : ReviewDto
{
    [MaxLength(500)]
    [Required]
    public string ReviewText { get; set; } = null!;
    [MaxLength(30)]
    [Required]
    public string Title { get; set; } = null!;
    [Required]
    public Guid RevieweeUuid { get; set; }
    [Required]
    public string RevieweeUsername { get; set; } = null!;
    //TODO: when cosmetics added, add user pfp here
}

public record SessionReviewDto : ReviewDto
{
    [MaxLength(500)]
    [Required]
    public string ReviewText { get; set; } = null!;
    [MaxLength(30)]
    [Required]
    public string Title { get; set; } = null!;
    //TODO: figure out whether session details or session game should be here
}