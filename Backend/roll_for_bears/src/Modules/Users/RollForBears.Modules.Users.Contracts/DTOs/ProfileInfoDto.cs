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
    //TODO: add profile picture support
    // public byte[] profilePicture {get; set;};
}