using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using RollForBears.Modules.Shared_Kernel;

namespace RollForBears.Modules.Users.Contracts.DTOs;

public partial class ProfileCosmeticsDto : ValidatableDtoBase
{
    public byte[] ProfilePicture { get; set; } = null!;
    [Required]
    [MinLength(7)][MaxLength(7)]
    public string BannerColor { get; set; } = "#FFFFFF";

    public override (bool, string) IsValidDto()
    {
        return ColorCodeRegex().IsMatch(BannerColor) ? 
            (true, "") : (false, "Invalid banner color");
    }

    [GeneratedRegex("^#[a-fA-F0-9]{6}$")]
    private static partial Regex ColorCodeRegex();
}