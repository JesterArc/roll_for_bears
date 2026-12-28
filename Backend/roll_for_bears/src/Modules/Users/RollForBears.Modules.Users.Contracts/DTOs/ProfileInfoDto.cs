using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using RollForBears.Modules.Shared_Kernel.JsonConverters;

namespace RollForBears.Modules.Users.Contracts.DTOs;

public sealed record ProfileInfoDto
{
    [JsonConverter(typeof(CustomJsonGuidConverter))]
    [Required]
    public Guid ProfileUuid { get; set; }
    [Required] 
    public string Username { get; set; } = null!;
    public byte[] ProfilePicture { get; set; } = null!;
    [Required]
    [MinLength(7)][MaxLength(7)]
    public string BannerColor { get; set; } = "#FFFFFF";
}