using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using RollForBears.Modules.Sessions.Contracts.Enums;
using RollForBears.Modules.Shared_Kernel;
using RollForBears.Modules.Shared_Kernel.JsonConverters;

namespace RollForBears.Modules.Sessions.Contracts.DTOs;

public sealed class SessionCreateRequestDto : ValidatableDtoBase
{
    [Required] 
    [MaxLength(100)]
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
    public string GameDescription { get; set; } = null!;
    [JsonConverter(typeof(CustomJsonDateTimeConverter))]
    public DateTime? NextSessionDate { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    [Required] 
    public PlayerRole PlayerRole { get; set; }

    public override (bool, string) IsValidDto()
    {
        if (Tagline is { Length: > 50 })
        {
            return (false, "Tagline cannot exceed 50 characters");
        }
        if (GameLanguage is { Length: > 32 })
        {
            return (false, "Game language cannot exceed 32 characters");
        }
        if (GameDescription is { Length: > 1024 })
        {
            return (false, "Game description cannot exceed 1024 characters");
        }
        if (NextSessionDate != null && NextSessionDate < DateTime.Now)
        {
            return (false, "Next session date cannot be set in the past");
        }
        if (MinimalPlayers < 1)
        {
            return (false, "Minimal players cannot be less than 1");
        }
        if (MaximalPlayers < MinimalPlayers)
        {
            return (false, "Maximal players cannot be less than minimal players");
        }
        return (true, "");
    }
}