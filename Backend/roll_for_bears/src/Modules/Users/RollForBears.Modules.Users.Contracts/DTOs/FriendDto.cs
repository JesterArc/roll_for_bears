using System.ComponentModel.DataAnnotations;

namespace RollForBears.Modules.Users.Contracts.DTOs;

public sealed record FriendDto
{
    [Required]
    public Guid Uuid { get; set; }
    [Required]
    public string Username { get; set; }
    [Required]
    public bool FriendshipMutual { get; set; } = false;
}