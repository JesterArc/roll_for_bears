using System.ComponentModel.DataAnnotations;

namespace RollForBears.Modules.Users.Contracts.DTOs;

public sealed class FriendRequestByUsernameGetDto
{
    [Required]
    public string Username { get; set; } = null!;
}