using System.ComponentModel.DataAnnotations;
using RollForBears.Modules.Users.Models;

namespace RollForBears.Modules.Social_Module.Models;

public class Review
{
    public required Guid ReviewUuid { get; set; }
    public required Guid ReviewerUuid { get; set; }
    public required double StarScore { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastUpdatedAt { get; set; }
}

public class PlayerReview : Review
{
    public required Guid RevieweeUuid { get; set; }
    [MaxLength(500)]
    public required string ReviewText { get; set; } = null!;
    [MaxLength(30)]
    public required string Title { get; set; } = null!;
}

public class SessionReview : Review
{
    public required Guid SessionUuid { get; set; }
    [MaxLength(500)]
    public required string ReviewText { get; set; } = null!;
    [MaxLength(30)]
    public required string Title { get; set; } = null!;
}