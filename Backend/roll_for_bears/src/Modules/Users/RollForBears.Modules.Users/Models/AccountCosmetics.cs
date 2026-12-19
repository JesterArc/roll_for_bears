using System.ComponentModel.DataAnnotations;

namespace RollForBears.Modules.Users.Models;

public partial class AccountCosmetics
{
    public required Guid CosmeticUuid { get; set; }
    public byte[] ProfilePicture { get; set; } = [];
    [MinLength(7)][MaxLength(7)]
    public required string BannerColor { get; set; } = "#FFFFFF";
    public required Guid AccountUuid { get; set; }
    
    public virtual Account Account { get; set; }
}