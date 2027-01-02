namespace RollForBears.Modules.Shared_Kernel.Events;

public record UserReviewed(Guid Uuid, Guid UserUuid, Guid ReviewUuid, DateTime TimeStamp) : Event(Uuid, TimeStamp);