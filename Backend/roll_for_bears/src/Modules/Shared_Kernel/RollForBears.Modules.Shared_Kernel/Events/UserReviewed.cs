namespace RollForBears.Modules.Shared_Kernel.Events;

public record UserReviewed(Guid Id, Guid UserUuid, Guid ReviewUuid, DateTime TimeStamp) : Event(Id, TimeStamp);