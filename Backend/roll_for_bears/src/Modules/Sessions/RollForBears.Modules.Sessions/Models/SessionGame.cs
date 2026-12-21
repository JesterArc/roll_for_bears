namespace RollForBears.Modules.Sessions.Models;

public partial class SessionGame
{
    public required Guid SessionGameUuid { get; set; }
    public required Guid SessionUuid { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime EndedAt { get; set; }
    public required string Attendance { get; set; }
    public virtual Session AssociatedSession { get; set; } = null!;
}