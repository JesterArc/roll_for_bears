using System.ComponentModel.DataAnnotations;

namespace RollForBears.Modules.Users.Contracts.DTOs;

public sealed record UsernamePictureDto
{
    [Required]
    public string Username { get; set; }
    public byte[]? ProfilePicture { get; set; }
}