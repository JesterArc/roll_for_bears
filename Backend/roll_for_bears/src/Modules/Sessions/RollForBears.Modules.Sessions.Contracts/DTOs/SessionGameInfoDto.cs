using System.Text.Json;
using System.Text.Json.Serialization;
using RollForBears.Modules.Sessions.Contracts.Enums;

namespace RollForBears.Modules.Sessions.Contracts.DTOs;

public class SessionGameInfoDto
{
    public DateTime StartedAt { get; set; }
    public DateTime EndedAt { get; set; }
    //TODO: when chat is added to backend, add it here
    public List<SessionAttendanceDto> Attendance { get; set; } = null!;
}

public class SessionAttendanceDto
{
    public Guid UserUuid { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public PlayerRole PlayerRole { get; set; }
    public string Username { get; set; } = null!;
}