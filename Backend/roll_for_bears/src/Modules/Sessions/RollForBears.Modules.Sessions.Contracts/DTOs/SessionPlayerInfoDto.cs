using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using RollForBears.Modules.Sessions.Contracts.Enums;

namespace RollForBears.Modules.Sessions.Contracts.DTOs;

public sealed record SessionPlayerInfoDto
{
    [Required]
    public Guid UserUuid { get; set; }
    [Required]
    public string Username { get; set; } = null!;
    [Required]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public PlayerRole Role { get; set; }
    public byte[]? ProfilePicture { get; set; }
}