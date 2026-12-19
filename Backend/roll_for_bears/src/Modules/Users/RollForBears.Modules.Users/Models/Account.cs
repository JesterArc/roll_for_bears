using System.ComponentModel.DataAnnotations;
using RollForBears.Modules.Users.Contracts.Enums;

namespace RollForBears.Modules.Users.Models;

public partial class Account
{
    public Guid Uuid { get; set; }
    public string HashWord { get; set; } = null!;
    public DateOnly CreatedAt { get; set; }
    [MaxLength(254)]
    public string Email { get; set; } = null!;
    public DateTime StatusChangedAt { get; set; }
    public string? Username { get; set; }
    public AccountStatus Status { get; set; }
    
    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public virtual ICollection<Friend> FriendsWith { get; set; } = new List<Friend>();
    public virtual ICollection<Friend> FriendOf { get; set; } = new List<Friend>();
    public virtual AccountCosmetics AccountCosmetics { get; set; } = null!;
}
