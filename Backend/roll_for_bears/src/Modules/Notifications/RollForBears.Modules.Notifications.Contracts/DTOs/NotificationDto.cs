namespace RollForBears.Modules.Notifications.Contracts.DTOs;

public class NotificationDto
{
    public required Guid Uuid { get; set; }
    public required string Message { get; set; }
    public required Guid TargetUuid { get; set; }
    public required string Type { get; set; }
    public required Guid OwnerUuid { get; set; }
    public required DateTime CreatedAt { get; set; }
}