namespace RollForBears.Modules.Sessions.Models;

public partial class SessionGame
{
    public required Guid SessionGameUuid { get; set; }
    public required Guid SessionUuid { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime EndedAt { get; set; }
    public Dictionary<string, string> Attendance { get; set; } = new();

    public virtual Session AssociatedSession { get; set; } = null!;
}