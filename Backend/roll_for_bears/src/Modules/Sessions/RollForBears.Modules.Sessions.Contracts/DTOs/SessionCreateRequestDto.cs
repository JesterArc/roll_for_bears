using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using RollForBears.Modules.Sessions.Contracts.Enums;
using RollForBears.Modules.Shared_Kernel;
using RollForBears.Modules.Shared_Kernel.JsonConverters;

namespace RollForBears.Modules.Sessions.Contracts.DTOs;

public sealed class SessionCreateRequestDto : ValidatableDtoBase
{
    [Required] 
    public string Name { get; set; } = null!;
    public string? Tagline {get; set; } = string.Empty;
    [Required] 
    public bool IsGeneratingNotes { get; set; }
    [Required] 
    public string GameSystem { get; set; } = null!;
    [JsonConverter(typeof(JsonStringEnumConverter))]
    [Required] 
    public GameType GameType { get; set; }
    [Required] 
    public int MinimalPlayers { get; set; }
    [Required] 
    public int MaximalPlayers { get; set; }
    [Required] 
    public string GameLanguage { get; set; } = null!;
    [Required]
    public string GameDescription { get; set; } = null!;
    [JsonConverter(typeof(CustomJsonDateTimeConverter))]
    public DateTime? NextSessionDate { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    [Required] 
    public PlayerRole PlayerRole { get; set; }

    public override (bool, string) IsValidDto()
    {
        //TODO: check if next session is in the future, check if minimal players is less than or equal to max
        throw new NotImplementedException();
    }
}