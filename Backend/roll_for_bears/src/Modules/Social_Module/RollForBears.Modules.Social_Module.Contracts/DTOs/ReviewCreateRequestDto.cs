using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using RollForBears.Modules.Shared_Kernel;
using RollForBears.Modules.Shared_Kernel.JsonConverters;

namespace RollForBears.Modules.Social_Module.Contracts.DTOs;

public class ReviewCreateRequestDto : ValidatableDtoBase
{
    [Required]
    public double StarScore { get; set; }
    
    public override (bool, string) IsValidDto()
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
    [Required]
    [JsonConverter(typeof(CustomJsonGuidConverter))]
    public Guid RevieweeUuid { get; set; }
}

public class SessionReviewCreateRequestDto : ReviewCreateRequestDto
{
    [MaxLength(500)]
    [Required]
    public string ReviewText { get; set; } = null!;
    [MaxLength(30)]
    [Required]
    public string Title { get; set; } = null!;
    [Required]
    [JsonConverter(typeof(CustomJsonGuidConverter))]
    public Guid SessionUuid { get; set; }
}