using System.Text.Json.Serialization;
using RollForBears.Modules.Sessions.Contracts.Enums;

namespace RollForBears.Modules.Sessions.Contracts.DTOs;

public sealed class SessionAttendeeDto
{
   [JsonPropertyName("user_uuid")]
   public required Guid UserUuid { get; set; }
   [JsonPropertyName("player_role")]
   [JsonConverter(typeof(JsonStringEnumConverter))]
   public required PlayerRole PlayerRole { get; set; }
}