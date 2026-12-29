using System.ComponentModel.DataAnnotations;

namespace RollForBears.Modules.Sessions.Contracts.DTOs;

public sealed class SessionJoinRequestInfoDto
{
    [Required]
    public Guid UserUuid { get; set; }
    [Required]
    public string Username { get; set; } = null!;
    [Required]
    public string Role { get; set; } = null!;
    public byte[]? ProfilePicture { get; set; }
}
