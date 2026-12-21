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
    //public byte[] ProfilePicture { get; set; } = [];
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
}

public record SessionReviewDto : ReviewDto
{
    [MaxLength(500)]
    [Required]
    public string ReviewText { get; set; } = null!;
    [MaxLength(30)]
    [Required]
    public string Title { get; set; } = null!;
    [Required]
    public Guid SessionUuid { get; set; }
}

public record SessionSpecificReviewDto : SessionReviewDto
{
    [Required]
    public int Attendance { get; set; } = 0;
}